# Solucionador de conflictos aéreos

Simulador de un espacio aéreo que detecta qué aeronaves incumplirán la distancia mínima de seguridad y propone cambios de velocidad para evitarlo. Es una aplicación de escritorio para Windows, hecha en C# con Windows Forms.

Proyecto en grupo de la asignatura **Informática II**.

## Qué hace

- **Planes de vuelo:** se introducen a mano o se cargan desde un fichero.
- **Detección de conflictos:** calcula, antes de simular, si dos vuelos se acercarán a menos de la distancia de seguridad.
- **Resolución:** propone nuevas velocidades y permite aplicarlas a todos los vuelos o solo a los seleccionados.
- **Simulación:** muestra los aviones, sus trayectorias y su distancia de seguridad. Se puede avanzar paso a paso o de forma automática, deshacer, reiniciar y duplicar la velocidad.
- **Filtro:** muestra solo los vuelos elegidos.
- **Informes en PDF** con los conflictos detectados.
- **Usuarios y compañías** guardados en una base de datos SQLite.

## Cómo funciona

Cada avión vuela en línea recta y a velocidad constante. Para cada pareja de vuelos se calcula el instante de máxima aproximación y la distancia entre ambos en ese momento. Si es menor que la distancia de seguridad, hay conflicto, y el programa reduce las velocidades de una en una unidad hasta encontrar valores que lo eviten.

## Estructura

| Carpeta | Contenido |
|---|---|
| `ClassLibrary1/` | Biblioteca `FlightLib`: vuelos, posiciones, conflictos y base de datos |
| `MenuPrincipal/` | Aplicación con interfaz gráfica |
| `SimulatorConsole/` | Simulador de consola de una versión anterior |

## Cómo ejecutarlo

Requisitos: Windows, Visual Studio 2022 y .NET Framework 4.7.2.

1. Clona o descarga el repositorio.
2. Abre `miVersion3.sln`.
3. Clic derecho en la solución → **Restaurar paquetes NuGet**.
4. Clic derecho en `misFormularios` → **Establecer como proyecto de inicio**.
5. Pulsa **F5** y regístrate en la pantalla de inicio de sesión.

Después, en el menú **Simulación**, introduce los planes de vuelo y los parámetros, e inicia la simulación.

## Formato del fichero de vuelos

Una línea por vuelo, con 11 campos separados por tabuladores:

```
id  aerolínea  velocidad  x_inicial  y_inicial  x_final  y_final  x_actual  y_actual  email  teléfono
```

## Limitaciones conocidas

- `SimulatorConsole` no compila con la versión actual de `FlightLib`.
- Aplicar las nuevas velocidades a los dos vuelos de un conflicto puede no resolverlo, porque cada una se calcula suponiendo que el otro avión mantiene la suya. Es mejor cambiar solo uno de los dos.
- Las contraseñas se guardan sin cifrar: no uses una contraseña real.

## Dependencias

iTextSharp 5.5.13.4 (AGPL), BouncyCastle.Cryptography 2.4.0 y System.Data.SQLite.

## Autores

Isaac Johera, Iván Ruiz, Martín Manzanero y Nemanja Cosic.
