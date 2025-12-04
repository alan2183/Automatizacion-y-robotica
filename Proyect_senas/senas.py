import cv2
import numpy as np

imagenes = [
    cv2.imread("alto.jpg"),
    cv2.imread("avanza.jpg"),
    cv2.imread("izq.jpg"),
    cv2.imread("derecha.jpg"),
    cv2.imread("retroceder.jpg")
]

tip_ids = [4, 8, 12, 16, 20]
pip_ids = [3, 6, 10, 14, 18]

def calcular_imagen(hand_landmarks, frame):
    h, w, _ = frame.shape
    dedos_levantados = 0
    tip_x = hand_landmarks.landmark[tip_ids[0]].x
    pip_x = hand_landmarks.landmark[pip_ids[0]].x
    if tip_x < pip_x:
        dedos_levantados += 1
    for tip, pip in zip(tip_ids[1:], pip_ids[1:]):
        tip_y = hand_landmarks.landmark[tip].y
        pip_y = hand_landmarks.landmark[pip].y
        if tip_y < pip_y:  # dedo levantado
            dedos_levantados += 1
    if dedos_levantados == 0:
        estado = "Puno"
        img = imagenes[0]
    elif dedos_levantados == 5:
        estado = "Mano abierta"
        img = imagenes[1]
    elif dedos_levantados == 2:
        estado = "Dos dedos"
        img = imagenes[2]
    elif dedos_levantados == 3:
        estado = "Tres dedos"
        img = imagenes[3]
    elif dedos_levantados == 1:
        estado = "Un dedo"
        img = imagenes[4]
    else:
        estado = f"{dedos_levantados} dedos"
        img = imagenes[1]


    if img is None:
        img = 255 * np.ones((200, 200, 3), dtype=np.uint8)


    texto = f"Gesto: {estado}"
    font = cv2.FONT_HERSHEY_SIMPLEX
    font_scale = 1
    grosor = 2
    (tam_x, tam_y), _ = cv2.getTextSize(texto, font, font_scale, grosor)
    pos = (frame.shape[1] - tam_x - 10, frame.shape[0] - 10)
    cv2.putText(frame, texto, pos, font, font_scale, (0, 0, 0), grosor)

    return cv2.resize(img, (200, 200))
