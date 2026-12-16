
public enum NPCState
{
    // El NPC espera el inicio de la emergencia.
    Idle = 0,

    // El NPC esta reaccionando a la emergencia.
    Reacting = 1,

    // El NPC se dirige hacia una zona segura.
    Evacuating = 2,

    // El NPC ha llegado correctamente a su destino.
    Evacuated = 3,

    // El NPC no puede continuar su evacuacion.
    Blocked = 4
}
