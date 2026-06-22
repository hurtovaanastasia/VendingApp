from flask import Blueprint, jsonify
from db import get_connection

lookups_bp = Blueprint('lookups', __name__)

@lookups_bp.get('/api/v1/lookups/<string:name>')
def get_lookups(name):
    conn = get_connection()
    if not conn:
        return jsonify({'error': 'DB error'}), 500
    cursor = conn.cursor()
    
    table_map = {
        'countries': ('Country', 'CountryID'),
        'paymenttypes': ('PaymentType', 'PaymentTypeID'),
        'machinestatuses': ('MachineStatus', 'StatusID')
    }
    
    if name.lower() not in table_map:
        return jsonify([])
        
    table, id_col = table_map[name.lower()]
    cursor.execute(f"SELECT {id_col} as Id, Name FROM {table}")
    
    results = [{'Id': row[0], 'Name': row[1]} for row in cursor.fetchall()]
    return jsonify(results)
