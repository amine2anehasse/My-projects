from flask import Flask, render_template, request, jsonify
import tensorflow as tf
import numpy as np
import cv2

app = Flask(__name__)

# Laad het beste model
model = tf.keras.models.load_model('cnn_model_v2.h5')  # jouw beste model
labels = [str(i) for i in range(43)]  # later kan je hier echte namen invullen

# Mapping van GTSRB class index naar verkeersbord naam
labels = [
    "Snelheidslimiet 20 km/h",
    "Snelheidslimiet 30 km/h",
    "Snelheidslimiet 50 km/h",
    "Snelheidslimiet 60 km/h",
    "Snelheidslimiet 70 km/h",
    "Snelheidslimiet 80 km/h",
    "Einde snelheidslimiet 80 km/h",
    "Snelheidslimiet 100 km/h",
    "Snelheidslimiet 120 km/h",
    "Verboden in te halen",
    "Verboden in te halen voor vrachtwagens",
    "Voorrang bij volgende kruising",
    "Voorrangsweg",
    "Geef voorrang",
    "Stop",
    "Verboden voor voertuigen",
    "Verboden voor vrachtwagens",
    "Verboden toegang",
    "Algemeen waarschuwing",
    "Voorrang bocht naar links",
    "Voorrang bocht naar rechts",
    "Dubbele bocht",
    "Oneffen weg",
    "Slippery road",
    "Wegversmalling rechts",
    "Wegwerkzaamheden",
    "Verkeerslichten",
    "Voetgangersoversteekplaats",
    "Kinderen oversteken",
    "Fietsers",
    "IJs / sneeuw",
    "Dieren oversteekplaats",
    "Einde snelheidsbeperkingen",
    "Rechts afslaan verplicht",
    "Links afslaan verplicht",
    "Rechts rechtdoor",
    "Links rechtdoor",
    "Rechtdoor",
    "Rechtdoor of rechts",
    "Rechtdoor of links",
    "Rondpunt",
    "Einde inhaalverbod",
    "Einde inhaalverbod voor vrachtwagens"
]


def preprocess_image(image_bytes):
    img = cv2.imdecode(np.frombuffer(image_bytes, np.uint8), cv2.IMREAD_COLOR)
    img = cv2.resize(img, (32, 32))
    img = img.astype('float32') / 255.0
    return np.expand_dims(img, axis=0)

@app.route('/')
def index():
    return render_template('index.html')

@app.route('/predict', methods=['POST'])
def predict():
    file = request.files['file']
    img = preprocess_image(file.read())
    pred = model.predict(img)
    class_id = int(np.argmax(pred))
    return jsonify({'prediction': labels[class_id]})

if __name__ == '__main__':
    app.run(host='0.0.0.0', port=5000, debug=True)
