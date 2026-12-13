# Práctica 5: XR Interaction Toolkit con OpenXR (Meta Quest)

Escena de realidad virtual en Unity 6 con **XR Interaction Toolkit 3.6.1** y **OpenXR**. Está configurada para Meta Quest y se probó con el simulador del XR Interaction Toolkit.

- **Vídeo**



https://github.com/user-attachments/assets/603d81ab-92cc-4456-8c1d-200e10547be5



## Ejercicio

Sobre un plano hay tres objetos, cada uno a una distancia distinta:

| Objeto | Distancia | Interacción | Respuesta |
|---|---|---|---|
| Cubo | ~2 m | Solo **Ray Interactor** (rayo) | Cambia de color al seleccionarlo |
| Esfera | ~4 m | Solo **Ray Interactor** (rayo) | Cambia de color al seleccionarlo |
| <!-- nombre del objeto --> (Asset Store) | ~0,5–1 m | Solo **Direct Interactor** (mano) | Actualiza la UI al agarrarlo |

---

## 1. Paquetes instalados

| Paquete | Para qué |
|---|---|
| XR Plugin Management | Gestiona qué proveedor XR se carga en cada plataforma |
| OpenXR Plugin | Estándar XR; funciona con Quest y con el simulador |
| XR Interaction Toolkit 3.6.1 | Interactores, interactables, locomoción y UI en XR |
| ↳ Sample *Starter Assets* | Prefabs ya configurados (XR Origin, mandos, acciones de entrada) |
| ↳ Sample *XR Interaction Simulator* | Probar en el editor con teclado y ratón |

Se usó el **simulador genérico del XR Interaction Toolkit** en lugar del Meta XR Simulator, como permite el enunciado si este último da problemas.

## 2. Configuración de OpenXR

En *Project Settings → XR Plug-in Management*:

| Plataforma | Proveedor | Uso |
|---|---|---|
| Windows (Standalone) | OpenXR | Simulador en el editor |
| Android | OpenXR + grupo **Meta Quest** | Build para las gafas |

**Perfiles de interacción** (*OpenXR → Enabled Interaction Profiles*, en ambas plataformas):

- **Oculus Touch Controller Profile**: mandos de Quest 2.
- **Meta Quest Touch Plus Controller Profile**: mandos de Quest 3 / 3S.

Los avisos de *Project Validation* se resolvieron con **Fix All**.

## 3. Escena

1. **Se eliminó la Main Camera.** El rig XR trae su propia cámara, que sigue la cabeza; con dos cámaras la vista sale mal.
2. **XR Origin** desde los *Starter Assets* (prefab *XR Interaction Setup*). Es el cuerpo del jugador: define el suelo, la cámara (cabeza) y los dos mandos con sus interactores. El mismo rig sirve para el simulador y para las gafas.
3. **XR Interaction Simulator**: permite probar la escena en el editor con teclado y ratón. Para compilar para Quest habría que desactivarlo.
4. **Plano** como suelo, con los tres objetos a distancias distintas.

### Rayo y mano por separado

En el XR Interaction Toolkit 3.x, cada mando trae un único **Near-Far Interactor** que hace a la vez de rayo (*far*) y de mano (*near*). El ejercicio pide separarlos, así que:

1. Se crearon dos **Interaction Layers**: `Ray` y `Direct`.
2. En cada mando se duplicó el Near-Far Interactor:

   | Interactor | Near casting | Far casting | Interaction Layer Mask | LineVisual |
   |---|---|---|---|---|
   | `Ray Interactor` | ✗ | ✓ | `Ray` | Activo |
   | `Direct Interactor` | ✓ | ✗ | `Direct` | Desactivado |

3. Cada objeto acepta solo la capa que le corresponde (*XR Grab Interactable → Interaction Layer Mask*):
   - cubo y esfera → `Ray`;
   - objeto de la Asset Store → `Direct`.

Un interactor solo puede seleccionar objetos cuya capa esté también en su máscara. Por eso el rayo no coge el objeto de la Asset Store y la mano no coge el cubo ni la esfera.

Duplicar el interactor, en lugar de crear un *Ray Interactor* y un *Direct Interactor* desde cero, conserva toda la configuración de entradas del Starter Assets.

### Componentes de los objetos interactuables

| Componente | Qué aporta | Si falta |
|---|---|---|
| Collider | Los interactores lo detectan | No se puede apuntar ni tocar |
| Rigidbody | Física: cae, rebota, se puede lanzar | No responde a la física al soltarlo |
| XR Grab Interactable | Lo marca como agarrable y define cómo se comporta al cogerlo | No se puede agarrar |

## 4. Scripts

Los dos scripts escuchan los eventos del interactable, `selectEntered` (al seleccionar o agarrar) y `selectExited` (al soltar). Así son independientes del tipo de interactor que los active.

### [`ColorOnSelect.cs`](Scripts/ColorOnSelect.cs): cubo y esfera

- Al seleccionar el objeto, cambia el color del material a `selectedColor`; al soltarlo, recupera el original (configurable con `revertOnRelease`).
- En URP Lit el color se cambia con la propiedad `_BaseColor`, porque `material.color` no funciona con ese shader.
- Se usa `renderer.material`, que crea una instancia del material por objeto: así el cubo y la esfera cambian de color por separado.

### [`GrabUIUpdater.cs`](Scripts/GrabUIUpdater.cs): objeto de la Asset Store

- Al agarrar el objeto, el texto muestra **agarrado**, la **mano** que lo coge y el **número de veces** que se ha cogido.
- La mano se obtiene con `args.interactorObject.handedness`.
- Al soltarlo, el texto vuelve a **suelto**.

### UI

Es un **Canvas en World Space** (escala 0,002, a 2 m del jugador y a la altura de los ojos) con un texto TextMeshPro. En realidad virtual la UI tiene que estar dentro del mundo: un Canvas en *Screen Space* no se ve en las gafas.

## 5. Simulación en el editor

Controles del XR Interaction Simulator, según el panel de ayuda que muestra en la ventana Game:

| Acción | Control |
|---|---|
| Moverse | WASD |
| Girar la vista | Botón derecho + ratón |
| Cambiar entre cabeza y mandos | Ver el panel de ayuda del simulador |
| Seleccionar / agarrar | Según el panel (gatillo / grip) |
