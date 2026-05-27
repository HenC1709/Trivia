# Trivia POO - Framework Lógico con Arquitectura Desacoplada

Este proyecto es un motor de trivia desarrollado en C# bajo principios de ingeniería de software avanzada. A diferencia de una implementación lineal, este sistema utiliza **Interfaces** e **Inyección de Dependencias** para separar completamente la lógica de juego del almacenamiento de datos.

## 🚀 Características Principales

* **Arquitectura Basada en Interfaces:** Uso de `ISaveSystem` para permitir el intercambio de sistemas de guardado (Consola, Unity, Base de Datos) sin alterar el núcleo del juego.
* **Persistencia Dual JSON:**
    * `questions.json`: Banco de recursos estáticos.
    * `user_profile.json`: Registro dinámico de progreso, récords y estadísticas del jugador.
* **Gestión de Estado POO:** Motor de juego encapsulado en `TriviaController` que controla el flujo, puntajes y validaciones.

## 🏗️ Estructura del Proyecto

```text
TriviaCore/
│
├── 📂 Data/
│   └── questions.json         # Base de datos de preguntas
│
├── 📂 Interfaz/
│   └── ISaveSystem.cs         # Contrato para cualquier sistema de guardado
│
├── 📂 Scripts/
│   └── 📂 Core/
│       ├── Question.cs        # Modelo de la entidad Pregunta
│       ├── UserProfile.cs     # Modelo de datos del Jugador
│       ├── TriviaController.cs# Cerebro del juego (Game Logic)
│       └── LocalConsoleSaveSystem.cs # Implementación de guardado para PC
│
├── 📂 Saves/
│   └── user_profile.json      # Archivo generado con el progreso del usuario
│
├── Program.cs                 # Punto de entrada y orquestador (UI de Consola)
└── Trivia.csproj              # Configuración de compilación y copiado de assets