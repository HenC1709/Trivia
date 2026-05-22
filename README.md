# Trivia POO - Motor Lógico en C#

Este es el núcleo lógico (Core) para un juego de trivia desarrollado en C# puro. Está diseñado bajo una arquitectura desacoplada, separando completamente las reglas del juego y los modelos de datos de la interfaz visual, preparando el terreno para su posterior implementación en **Unity**.

## 🧠 Estructura y Pilares de POO Aplicados

El proyecto implementa de manera estricta los fundamentos de la Programación Orientada a Objetos:

*   **Encapsulamiento:** Las variables críticas de las preguntas (`_correctOptionIndex`, `_options`) se mantienen privadas dentro de `Question.cs`, exponiendo únicamente propiedades de solo lectura (`get`) para proteger la integridad de los datos.
*   **Abstracción:** El controlador `TriviaController.cs` expone métodos simples para responder y avanzar en el juego, ocultando la complejidad matemática del manejo de índices y puntajes.
*   **Arquitectura Limpia:** La lógica del juego no depende de ninguna librería externa ni del motor de renderizado, facilitando su portabilidad y testeo.

## 📂 Estructura del Proyecto

```text
TriviaCore/
│
├── 📂 Scripts/
│   └── 📂 Core/
│       ├── Question.cs            # Modelo de la estructura de la pregunta
│       └── TriviaController.cs    # Motor del flujo del juego y puntajes
│
├── Program.cs                     # Interfaz de prueba en consola (CLI)
└── README.md                      # Documentación del proyecto