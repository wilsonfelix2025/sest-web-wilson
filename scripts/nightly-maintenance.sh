#!/usr/bin/env bash
#-------------------------------------------------------------------------------
# Nightly maintenance script for Ubuntu Server 24.04
# Performs unattended updates, deep maintenance tasks, failure reporting, and
# issues a forced reboot at the end. Designed for daily execution via cron.
#-------------------------------------------------------------------------------

set -uo pipefail

PATH=/usr/local/sbin:/usr/local/bin:/usr/sbin:/usr/bin:/sbin:/bin

EMAIL_RECIPIENT="gtep-ti@puc-rio.br"
LOG_FILE="/var/log/nightly-maintenance.log"
LOCK_FILE="/var/run/nightly-maintenance.lock"
SESSION_LOG="/tmp/nightly-maintenance.$(date +%Y%m%d%H%M%S).log"
HOSTNAME_FQDN="$(hostname -f 2>/dev/null || hostname)"

FAILED_STEPS=()

cleanup() {
    rm -f "$SESSION_LOG"
}
trap cleanup EXIT

require_root() {
    if [[ $(id -u) -ne 0 ]]; then
        echo "[$(date -Iseconds)] ERRO: este script deve ser executado como root." >&2
        exit 1
    fi
}

init_logging() {
    mkdir -p "$(dirname "$LOG_FILE")"
    touch "$LOG_FILE"
    chmod 640 "$LOG_FILE"

    exec 9>"$LOCK_FILE"
    if ! flock -n 9; then
        printf '[%s] Outra execução do script já está em andamento. Encerrando.\n' "$(date -Iseconds)" | tee -a "$LOG_FILE"
        exit 0
    fi

    exec > >(tee -a "$LOG_FILE" | tee "$SESSION_LOG" >/dev/null) 2>&1
}

log() {
    printf '[%s] %s\n' "$(date -Iseconds)" "$*"
}

run_step() {
    local description="$1"
    shift

    log "Iniciando: $description"
    if "$@"; then
        log "Concluído: $description"
        return 0
    fi

    local status=$?
    FAILED_STEPS+=("$description (código $status)")
    log "ERRO: $description falhou (código $status)"
    return $status
}

send_failure_email() {
    if [[ ${#FAILED_STEPS[@]} -eq 0 ]]; then
        return 0
    fi

    if ! command -v mail >/dev/null 2>&1; then
        log "Comando 'mail' não encontrado; impossivel enviar email de falha."
        return 1
    fi

    local subject="[$HOSTNAME_FQDN] Falha na manutenção noturna"
    {
        echo "Falhas detectadas durante a execução da manutenção noturna em $HOSTNAME_FQDN."
        echo
        echo "Etapas com falha:"
        for step in "${FAILED_STEPS[@]}"; do
            echo " - $step"
        done
        echo
        echo "Trecho do log desta execução:";
        echo "------------------------------------------------------------"
        if [[ -s "$SESSION_LOG" ]]; then
            tail -n 200 "$SESSION_LOG"
        else
            echo "Sessão de log vazia ou indisponível."
        fi
        echo "------------------------------------------------------------"
        echo
        echo "O servidor será reiniciado automaticamente ao final conforme configurado."
    } | mail -s "$subject" "$EMAIL_RECIPIENT"
}

snap_refresh_if_available() {
    if command -v snap >/dev/null 2>&1; then
        run_step "Atualizando pacotes Snap" snap refresh
    else
        log "Snap não instalado; etapa de atualização Snap ignorada."
    fi
}

fstrim_if_available() {
    if command -v fstrim >/dev/null 2>&1; then
        run_step "Executando fstrim em todos os sistemas de arquivos" fstrim -av
    else
        log "fstrim não disponível; etapa de TRIM ignorada."
    fi
}

require_root
init_logging

log "--- Manutenção noturna iniciada no host $HOSTNAME_FQDN ---"

run_step "Reconfigurando pacotes pendentes (dpkg --configure -a)" dpkg --configure -a
run_step "Corrigindo dependências quebradas" env DEBIAN_FRONTEND=noninteractive apt-get -y -f install
run_step "Atualizando índices de pacotes (apt-get update)" apt-get update
run_step "Aplicando atualizações críticas (apt-get full-upgrade)" env DEBIAN_FRONTEND=noninteractive apt-get -y -o Dpkg::Options::=\"--force-confdef\" -o Dpkg::Options::=\"--force-confnew\" full-upgrade

snap_refresh_if_available

run_step "Removendo pacotes órfãos (autoremove)" env DEBIAN_FRONTEND=noninteractive apt-get -y autoremove --purge
run_step "Autoclean do cache APT" apt-get autoclean
run_step "Limpeza completa do cache APT" apt-get clean

run_step "Executando verificação de falhas do systemd" bash -c 'systemctl --failed || true'
run_step "Compactando logs do journal (30 dias)" journalctl --vacuum-time=30d
fstrim_if_available

log "Resumo das falhas registradas: ${#FAILED_STEPS[@]}"
if [[ ${#FAILED_STEPS[@]} -gt 0 ]]; then
    for step in "${FAILED_STEPS[@]}"; do
        log " - $step"
    done
    send_failure_email
else
    log "Todas as etapas concluídas sem falhas."
fi

log "Sincronizando sistema de arquivos antes do reboot forçado."
sync

log "Reiniciando o sistema agora (systemctl reboot --force)."
sleep 5
systemctl reboot --force

