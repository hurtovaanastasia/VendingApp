from flask import Flask
from flask_cors import CORS
from routes.auth import auth_bp
from routes.vending import vending_bp
from routes.dashboard import dashboard_bp
from routes.lookups import lookups_bp
from routes.notifications import notifications_bp

app = Flask(__name__)
CORS(app)

app.register_blueprint(auth_bp)
app.register_blueprint(vending_bp)
app.register_blueprint(dashboard_bp)
app.register_blueprint(lookups_bp)
app.register_blueprint(notifications_bp)

if __name__ == '__main__':
    app.run(host='0.0.0.0', debug=True, port=8086)
