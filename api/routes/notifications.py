from flask import Blueprint, jsonify, request

notifications_bp = Blueprint('notifications', __name__)

@notifications_bp.post('/api/v1/notifications/log')
def log_notification():
    data = request.get_json()
    # In a real app we'd save it, here we just return OK
    return jsonify({'success': True})
