import cv2
import math

imagenes = [cv2.imread("abierta.png"), cv2.imread("entrecerrada.png"), cv2.imread("cerrada.png")]

def distance(p1, p2):
    return math.hypot(p2[0] - p1[0], p2[1] - p1[1])

def calcular_imagen(hand_landmarks, frame):
    h, w, _ = frame.shape
    tip_y = hand_landmarks.landmark[8].y * h
    wrist_y = hand_landmarks.landmark[0].y * h

    mano_abierta = wrist_y - tip_y
    mano_abierta_norm = max(0, min(1, mano_abierta / 300))

    estado = ""
    if mano_abierta_norm > 0.66:
        estado = "Abierta"
        img = imagenes[0]
    elif mano_abierta_norm > 0.33:
        estado = "Entre cerrada"
        img = imagenes[1]
    else:
        estado = "Cerrada"
        img = imagenes[2]

    texto = f"Mano: {estado}"
    font = cv2.FONT_HERSHEY_SIMPLEX
    font_scale = 1
    grosor = 2
    (tam_x, tam_y), _ = cv2.getTextSize(texto, font, font_scale, grosor)
    pos = (frame.shape[1] - tam_x - 10, frame.shape[0] - 10)

    cv2.putText(frame, texto, pos, font, font_scale, (0, 0, 0), grosor)

    return cv2.resize(img, (200, 200))

