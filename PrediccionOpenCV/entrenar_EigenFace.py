import cv2
import os
import numpy as np

def train(images, labels):
    face_recognizer = cv2.face.EigenFaceRecognizer_create()
    print("Inicia Entrenamiento...")
    face_recognizer.train(images, np.array(labels))
    print("Entrenamiento Finalizado")
    dir = "C:/Users/chofi/PycharmProjects/AutomatizacionYRobotica/E4_ConvolutionalNeuralNetwork/modelo/"
    face_recognizer.write(dir + 'modeloEigenFace.xml')
    print("Modelo almacenado!!!")

images = []
labels = []

dataset_dir = r"C:/Users/chofi/PycharmProjects/AutomatizacionYRobotica/E4_ConvolutionalNeuralNetwork/F1-Entrenamiento"

label = 0
for persona in os.listdir(dataset_dir):
    persona_path = os.path.join(dataset_dir, persona)

    if not os.path.isdir(persona_path):
        continue

    for archivo in os.listdir(persona_path):
        ruta_img = os.path.join(persona_path, archivo)
        img = cv2.imread(ruta_img, cv2.IMREAD_GRAYSCALE)  # Leer en escala de grises

        if img is None:
            print(f"No se pudo leer: {ruta_img}")
            continue

        img = cv2.resize(img, (200, 200))

        images.append(img)
        labels.append(label)

    print(f"Persona '{persona}' asignada a etiqueta: {label}")
    label += 1

train(images, labels)
