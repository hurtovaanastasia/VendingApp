from flask import Blueprint, request, jsonify
from db import get_connection
import bcrypt

auth_bp = Blueprint('auth', __name__)

@auth_bp.post('/api/v1/auth/login')
def login():
    data = request.get_json()
    if not data or 'login' not in data or 'password' not in data:
        return jsonify({'error': 'Missing login or password'}), 400
        
    conn = get_connection()
    if not conn:
        return jsonify({'error': 'Database connection error'}), 500
        
    cursor = conn.cursor()
    cursor.execute("SELECT UserID, FullName, Role, PasswordHash FROM Users WHERE Login = ?", data['login'])
    user = cursor.fetchone()
    
    if user:
        user_id, full_name, role, password_hash = user
        # verify hash
        if bcrypt.checkpw(data['password'].encode('utf-8'), password_hash.encode('utf-8')):
            return jsonify({
                'success': True,
                'user': {
                    'id': user_id,
                    'fullName': full_name,
                    'role': role
                }
            }), 200
            
    return jsonify({'error': 'Invalid credentials'}), 401
