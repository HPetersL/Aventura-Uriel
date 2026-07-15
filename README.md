# Mystic_Parasyte - La Aventura de Uriel - Prototipo 2D en Unity

![Unity](https://img.shields.io/badge/Unity-100000?style=for-the-badge&logo=unity&logoColor=white)
![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=c-sharp&logoColor=white)

Prototipo jugable de un videojuego 2D estilo *Top-Down Action-RPG* desarrollado en Unity. Este proyecto fue construido con un fuerte enfoque en el **Análisis y Diseño de Sistemas**, priorizando la modularidad del código, la escalabilidad de la arquitectura y la implementación de patrones de diseño de software aplicados a videojuegos.

## Características Técnicas Destacadas

*   **Máquina de Estados Finita (FSM):** Implementación de una IA avanzada para el Jefe Final con 4 estados transicionales (Dormido, Persiguiendo, Cargando, Atacando) gestionados mediante variables de tiempo (`Cooldowns`) y cálculo de vectores de distancia.
*   **Sistemas Modulares:** Arquitectura orientada a componentes. Los enemigos (fantasmas y enjambres) heredan comportamientos de un script centralizado, optimizando el uso de memoria y facilitando la creación de nuevas variaciones desde el *Inspector*.
*   **Gestión Asíncrona (Corrutinas):** Uso de rutinas asíncronas para el manejo de transiciones de nivel, *Checkpoints* y el sistema de reaparición (*Respawn*), bloqueando temporalmente el motor de físicas (`Rigidbody2D`) para evitar colisiones erráticas durante los fundidos a negro.
*   **Manejo de Estados de Alerta (Aggro Reset):** Algoritmo de "Leash" para los enemigos que memoriza sus coordenadas iniciales (`Vector2`) y fuerza un retorno pacífico si el jugador sale del radio de detección, evitando desbordamientos de persecución en el mapa.
*   **Trazabilidad y Debugging:** Integración de un sistema de registro de eventos clave en consola (`Debug.Log`) para la trazabilidad de acciones del usuario y validación de estados internos del sistema.
*   **Game Feel & UI Dinámica:** Interfaz de usuario automatizada mediante `Grid Layout Groups` y retroalimentación háptica visual utilizando impulsos de cámara con *Cinemachine*.

## Estructura del Proyecto

El proyecto sigue una convención estricta de nomenclatura en inglés y un diseño de carpetas limpio:
*   `Scripts/`: Lógica centralizada en C# (HealthSystem, FSM del Jefe, IA Enemiga, Transiciones).
*   `Scenes/`: Escenas separadas lógicamente (Menú Principal, Nivel de Juego, Pantalla de Victoria/Monetización).
*   `Prefabs/`: Objetos prefabricados escalables listos para instanciar (Enemigos, Trampas, Portales).

## Mecánicas de Juego

1.  **Exploración y Combate:** Movimiento cinemático en 4 direcciones con sistema de daño bidireccional mediante *Triggers* etéreos.
2.  **Habitaciones de Trampas (Gauntlet):** Navegación en grillas de 7x7 esquivando pinchos estáticos y enjambres de enemigos.
3.  **Telegraphing:** El jefe final telegrafía sus ataques (cambio de color a rojo), exigiendo reflejos y estrategia por parte del jugador.

## Instalación y Ejecución

1. Clonar el repositorio:
   ```bash
   git clone [https://github.com/TU_USUARIO/Aventura-Uriel.git](https://github.com/TU_USUARIO/Aventura-Uriel.git)
