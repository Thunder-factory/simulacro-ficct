# FICCT Fire Evacuation Simulator

Simulador 3D de evacuación ante incendios desarrollado con Unity. El jugador debe desplazarse por un edificio, reaccionar ante una emergencia, utilizar extintores y alcanzar una zona segura mientras los NPC intentan evacuar el lugar.

## Características

- Simulación de emergencia por incendio.
- Fuego dinámico con posibilidad de propagación.
- Humo con reducción de visibilidad y daño al jugador.
- Sistema de alarmas y efectos de audio.
- Evacuación autónoma de estudiantes y profesores mediante NavMesh.
- Control del jugador en primera persona.
- Interacción y uso de extintores.
- Zonas seguras de evacuación.
- Sistema de salud, daño por fuego y humo.
- Estadísticas y resultados al finalizar la simulación.
- Reinicio y salida desde la interfaz del juego.

## Demostración y ejecutable

El video de demostración y el ejecutable construido están disponibles en la siguiente carpeta de OneDrive:

[Video de demostración y build](https://1drv.ms/f/c/7067b6f6ccf3f914/IgAMkpB6rzjkSL255qOzRvQSAUEzduf96I4A3byLPJlAKPE?e=ELDyi2)

## Requisitos

- Unity `6000.7.0f1`.
- Sistema operativo compatible con Unity.
- Para ejecutar el build disponible, Linux de 64 bits con arquitectura x86-64.

## Ejecución desde Unity

1. Clonar el repositorio:

   ```bash
   git clone <URL_DEL_REPOSITORIO>
   cd simulacro-ficct
   ```

2. Abrir el proyecto con Unity `6000.7.0f1`.

3. Abrir la escena:

   ```text
   Assets/Game/Scenes/FireSimulation.unity
   ```

4. Presionar `Play` en el editor.

La escena `FireSimulation` está configurada como escena principal de la build.

## Controles

| Acción | Tecla o control |
|---|---|
| Moverse | `W`, `A`, `S`, `D` |
| Mirar | Movimiento del mouse |
| Correr | `Shift izquierdo` |
| Interactuar | `E` |
| Utilizar extintor | Botón izquierdo del mouse |
| Soltar extintor | `G` |
| Liberar el cursor | `Esc` |

El cursor vuelve a bloquearse al hacer clic dentro de la ventana del juego.

## Flujo de la simulación

1. La simulación comienza en estado normal.
2. La emergencia se activa automáticamente después de un periodo de espera.
3. Se activan el fuego, el humo, las alarmas y la evacuación de los NPC.
4. El jugador puede combatir el fuego con los extintores disponibles.
5. La simulación termina cuando el jugador evacúa correctamente o cuando falla la evacuación.
6. Se muestran estadísticas del jugador, los NPC, los incendios y los extintores utilizados.

## Estructura principal

```text
Assets/
└── Game/
    ├── Audio/
    ├── Input/
    ├── Materials/
    ├── Prefabs/
    ├── Scenes/
    │   └── FireSimulation.unity
    └── Scripts/
        ├── Core/
        ├── Emergency/
        ├── Evacuation/
        ├── Interactables/
        ├── Player/
        └── UI/
```

## Sistemas principales

- `Core`: estados, ciclo de simulación, resultados y estadísticas.
- `Emergency`: fuego, humo y alarmas.
- `Evacuation`: navegación y comportamiento de los NPC.
- `Interactables`: interacción y funcionamiento de los extintores.
- `Player`: movimiento, salud, daño, interacción y evacuación.
- `UI`: interfaz de salud, temporizador, interacción, equipo y resultados.

## Build disponible

Existe una build para Linux en:

```text
Builds/Linux/v0.9.0/
```

Para ejecutarla:

```bash
cd Builds/Linux/v0.9.0
./FICCTFireEvacuation.x86_64
```

Versión de la build: `0.9.0`.

También puede descargarse desde la carpeta de OneDrive enlazada en [Demostración y ejecutable](#demostración-y-ejecutable).

## Dependencias principales de Unity

- Universal Render Pipeline.
- Input System.
- AI Navigation.
- ProBuilder.
- Unity UI.

Las versiones exactas se encuentran en `Packages/manifest.json`.

## Recursos externos

El proyecto incluye recursos de modelos, materiales, señales industriales y extintores dentro de `Assets/`. Debe verificarse la licencia de cada paquete antes de distribuir públicamente el proyecto o sus builds.

## Estado del proyecto

Versión actual: `0.9.0`.

El proyecto se encuentra en desarrollo y puede requerir ajustes adicionales de balance, presentación y configuración antes de una distribución final.
