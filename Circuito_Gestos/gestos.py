import cv2
import mediapipe as mp
import socket

UDP_IP = "127.0.0.1"
UDP_PORT = 5051


sock = socket.socket(socket.AF_INET, socket.SOCK_DGRAM)
print(f"Socket UDP configurado: {UDP_IP}:{UDP_PORT}")


mp_hands = mp.solutions.hands
mp_drawing = mp.solutions.drawing_utils


hands = mp_hands.Hands(
    max_num_hands=1,
    min_detection_confidence=0.7,
    min_tracking_confidence=0.5
)



def contar_dedos(hand_landmarks):

    dedos = []
    tips = [4, 8, 12, 16, 20]

    if hand_landmarks.landmark[tips[0]].x < hand_landmarks.landmark[tips[0] - 1].x:
        dedos.append(1)
    else:
        dedos.append(0)

    for tip in tips[1:]:
        if hand_landmarks.landmark[tip].y < hand_landmarks.landmark[tip - 2].y:
            dedos.append(1)
        else:
            dedos.append(0)

    return dedos.count(1)


cap = cv2.VideoCapture(0)

while True:
    ret, frame = cap.read()
    if not ret:
        break


    frame = cv2.flip(frame, 1)


    rgb = cv2.cvtColor(frame, cv2.COLOR_BGR2RGB)


    result = hands.process(rgb)

    accion = "stop"

    if result.multi_hand_landmarks:
        for hand_landmarks in result.multi_hand_landmarks:

            mp_drawing.draw_landmarks(frame, hand_landmarks, mp_hands.HAND_CONNECTIONS)


            dedos = contar_dedos(hand_landmarks)


            if dedos == 0:
                accion = "Alto"
            elif dedos == 5:
                accion = "Avanzar"
            elif dedos == 1:
                accion = "Retroceder"
            elif dedos == 2:
                accion = "Izquierda"
            elif dedos == 3:
                accion = "Derecha"

            try:
                sock.sendto(accion.encode('utf-8'), (UDP_IP, UDP_PORT))
            except socket.error as e:
                print(f"Error al enviar datos UDP: {e}")


    cv2.putText(frame, f"Gesto: {accion}", (30, 50),
                cv2.FONT_HERSHEY_SIMPLEX, 1.2, (0, 255, 0), 3)

    cv2.imshow("Control por senass", frame)


    if cv2.waitKey(1) & 0xFF == 27:
        break


cap.release()
cv2.destroyAllWindows()
sock.close()
print("Recursos liberados y programa finalizado.")