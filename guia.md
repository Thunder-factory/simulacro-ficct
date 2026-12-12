# Guía: Integrar Visual Studio Code con Unity en Linux

## 1. Objetivo

Configurar Visual Studio Code (VS Code) como editor externo de scripts C# en Unity, utilizando Linux y una instalación de VS Code mediante Snap.

## 2. Requisitos

- Unity instalado.
- Visual Studio Code instalado mediante Snap.
- Paquete Visual Studio Editor actualizado en Unity Package Manager.

## 3. Verificar la instalación de VS Code

Abrir una terminal y ejecutar:

    which code

Resultado esperado:

    /snap/bin/code

Comprobar que VS Code funciona:

    code --version

## 4. Crear un lanzador para Unity

Unity puede tener dificultades para reconocer directamente el ejecutable de VS Code instalado mediante Snap.

Para solucionarlo, creamos un pequeño lanzador.

Ejecutar en la terminal:

    mkdir -p ~/.local/bin

    cat > ~/.local/bin/unity-vscode <<'EOF'
    #!/bin/bash
    exec /snap/bin/code "$@"
    EOF

    chmod +x ~/.local/bin/unity-vscode

### ¿Qué hace este código?

- mkdir -p: crea la carpeta si no existe.
- cat >: crea el archivo del lanzador.
- #!/bin/bash: indica que se ejecutará mediante Bash.
- exec: inicia VS Code y le transmite los argumentos recibidos.
- chmod +x: otorga permisos de ejecución.

## 5. Configurar Unity

Dentro de Unity:

1. Abrir Edit → Preferences.
2. Seleccionar External Tools.
3. Buscar External Script Editor.
4. Pulsar Browse.
5. Buscar el archivo:

    /home/usuario/.local/bin/unity-vscode

6. Seleccionarlo como editor externo.

### Truco importante: Ctrl + L

Cuando se abre el explorador de archivos, presionar:

    Ctrl + L

Esto permite escribir directamente una ruta de archivo o carpeta, sin navegar manualmente por todos los directorios.

Por ejemplo:

    /home/usuario/.local/bin/unity-vscode

Nota: ~ representa la carpeta personal del usuario. Al introducir rutas en el explorador es preferible utilizar la ruta absoluta.

## 6. Configurar los argumentos del editor

Si Unity muestra el campo External Script Editor Args, utilizar:

    --goto "$(File):$(Line):$(Column)"

Esto permite que Unity envíe a VS Code:

- El archivo C# que se desea abrir.
- La línea correspondiente.
- La columna del cursor.

## 7. Comprobar la integración

1. Abrir el panel Project de Unity.
2. Buscar cualquier archivo .cs.
3. Hacer doble clic.
4. Comprobar que VS Code se abre directamente en el archivo seleccionado.

## 8. Resultado final

Unity utiliza Visual Studio Code como editor externo y puede abrir los scripts C# desde el propio proyecto.

Importante: No es necesario reinstalar VS Code ni modificar su instalación de Snap para utilizar esta integración.













## Custom stairs

Dimensions
x=0.28, y=0.4, z=3

Step 1
Position
x=-4.94, y=1.55, z=0

Step 2
Position
x=-5.22, y=1.35, z=0

Step 3
Position
x=-5.50, y=1.15, z=0

Step 4
Position
x=-5.78, y=0.95, z=0

Step 5
Position
x=-6.06, y=0.75, z=0

Step 6
Position
x=-6.34, y=0.55, z=0

Step 7
Position
x=-6.62, y=0.35, z=0

Step 8
Position
x=-6.90, y=0.15, z=0

Step 9
Position
x=-7.18, y=-0.05, z=0

Step 10
Position
x=-7.46, y=-0.25, z=0
