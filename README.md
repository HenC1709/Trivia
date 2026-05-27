# Trivia POO - Motor Lógico y Sistema de Persistencia Dual en C#

Este es el núcleo lógico (Core) para un juego de trivia desarrollado en C# puro. Está diseñado bajo una arquitectura desacoplada, separando completamente las reglas del juego de los datos del juego. Implementa un sistema de persistencia dual basado en archivos JSON para recursos del juego y guardados del usuario.

## 🧠 Estructura y Pilares de POO Aplicados

*   **Encapsulamiento:** Propiedades protegidas con tipado seguro contra nulos (`null!`) para garantizar que el deserializador de .NET inicialice los objetos correctamente sin comprometer la integridad del programa.
*   **Responsabilidad Única (SRP):** Se separó la gestión del juego de la gestión de archivos. `TriviaController.cs` maneja el flujo de la partida, mientras que `SaveSystem.cs` se encarga exclusivamente de la persistencia en disco.
*   **Persistencia Dual:** 
    *   *Lectura Estática:* `questions.json` actúa como base de datos local para el contenido del juego.
    *   *Escritura Dinámica:* `user_profile.json` guarda el progreso, récords y estadísticas del jugador en tiempo real.

## 📂 Estructura del Proyecto

```text
TriviaCore/
│
├── 📂 Data/
│   └── questions.json         # Banco de preguntas (Solo Lectura)
│
├── 📂 Saves/
│   └── user_profile.json      # Perfil y récords del jugador (Lectura/Escritura)
│
├── 📂 Scripts/
│   └── 📂 Core/
│       ├── Question.cs        # Modelo de datos de la pregunta
│       ├── TriviaController.cs# Motor del flujo de partida
│       ├── UserProfile.cs     # Entidad del jugador y estadísticas
│       └── SaveSystem.cs      # Administrador de archivos de guardado
│
├── Program.cs                 # Orquestador del juego e interfaz de consola
└── README.md                  # Documentación del proyecto

```
💻 Instalación y Ejecución
Clona el repositorio.

Asegúrate de tener instalado el SDK de .NET.

Ejecuta el comando:
```text
Bash
dotnet run
