# 🎮 Trivia Game

Trivia de preguntas mezcladas (cultura general, programación, planetas y cultura geek/gamer) desarrollada en **Unity** y migrada desde una versión original en **C# Console**.

## 📖 Descripción

El jugador responde preguntas de opción múltiple (4 alternativas) elegidas al azar de un banco de 50 preguntas mezcladas. Cuenta con un sistema de vidas, puntaje, guardado de récord personal y calificación final por estrellas.

## 🕹️ Cómo se juega

1. Ingresa tu nombre en el menú principal (o se carga automáticamente si ya jugaste antes).
2. Responde las preguntas que aparecen en pantalla seleccionando una de las 4 opciones.
3. Respuesta correcta → +10 puntos. Respuesta incorrecta → -5 puntos y pierdes una vida ❤️.
4. Tienes 5 vidas. El juego termina al perderlas todas o al responder las 50 preguntas.
5. Al finalizar, se muestra tu puntaje, tu récord histórico y una calificación de 1 a 3 estrellas.

## 🗂️ Categorías de preguntas

| Categoría | Cantidad |
|---|---|
| 🪐 Planetas | 10 |
| 📚 Cultura general / Historia | 20 |
| 💻 Programación (C# / POO) | 10 |
| 🎮 Cultura geek / gamer | 10 |

## 🏗️ Arquitectura

El proyecto sigue principios de **Clean Architecture**, separando la lógica de negocio de la implementación específica de Unity:

```
Scripts/
├── Core/                  # Lógica pura, sin dependencias de Unity
│   ├── Question.cs
│   ├── TriviaController.cs
│   ├── UserProfile.cs
│   └── DataValidator.cs
│
├── Infrastructure/        # Implementaciones específicas de Unity
│   ├── ISaveSystem.cs
│   ├── UnitySaveSystem.cs
│   └── QuestionLoader.cs
│
└── UI/                    # MonoBehaviours que conectan lógica con la interfaz
    ├── MenuController.cs
    ├── GameController.cs
    ├── PauseController.cs
    ├── ResultController.cs
    └── AudioManager.cs
```

Esto permite que la lógica del juego (`TriviaController`, `Question`, `UserProfile`) sea completamente independiente del motor, facilitando pruebas y reutilización (la misma lógica funcionó tanto en la versión de consola como en Unity sin cambios).

## 🎬 Escenas

- **MenuScene** — Menú principal con campo de nombre, récord personal y botones de jugar/salir.
- **GameScene** — Escena de juego con preguntas, opciones, vidas, puntaje y panel de pausa superpuesto.
- **ResultScene** — Pantalla de resultados con puntaje final, nombre del jugador y calificación por estrellas.

## 💾 Persistencia

El progreso del jugador (nombre y récord) se guarda localmente en formato JSON usando `Application.persistentDataPath`, mediante `UnitySaveSystem` (implementación de `ISaveSystem`).

## 🛠️ Tecnologías

- **Unity** (C#)
- **Newtonsoft.Json** para serialización/deserialización
- **TextMeshPro** para la interfaz
- Assets de UI y sonido del pack de **Kenney**

## 📌 Estado del proyecto

✅ Menú principal con guardado de jugador
✅ Sistema de preguntas aleatorias
✅ Sistema de vidas y puntaje
✅ Panel de pausa
✅ Pantalla de resultados con estrellas
🔜 AudioManager con efectos de sonido (en progreso)