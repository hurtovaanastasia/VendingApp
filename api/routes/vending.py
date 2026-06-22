from flask import Blueprint, jsonify, request
from db import get_connection

vending_bp = Blueprint('vending', __name__)

@vending_bp.get('/api/v1/vendingmachines')
def get_vending_machines():
    conn = get_connection()
    if not conn:
        return jsonify({'error': 'DB error'}), 500
    cursor = conn.cursor()
    
    query = """
    SELECT 
        vm.MachineID as MachineId, vm.Location, vm.Model, pt.Name as PaymentName, vm.FullIncome,
        vm.SerialNumber, vm.InventoryNumber, vm.Manufacturer, vm.ManufactureDate,
        vm.DateOfCommissioning, vm.LastVerificationDate, vm.VerificationInterval,
        vm.ResourceHours, vm.DateOfNextFixing, vm.MaintenanceTimeHours,
        ms.Name as StatusName, c.Name as CountryName, vm.InventoryDate,
        us.FullName as LastCheckedByUserName,
        vm.MachineStatusID
    FROM VendingMachines vm
    LEFT JOIN PaymentType pt ON vm.PaymentTypeID = pt.PaymentTypeID
    LEFT JOIN MachineStatus ms ON vm.MachineStatusID = ms.StatusID
    LEFT JOIN Country c ON vm.CountryID = c.CountryID
    LEFT JOIN Users us ON vm.LastCheckedByUserID = us.UserID
    """
    cursor.execute(query)
    columns = [column[0] for column in cursor.description]
    results = []
    for row in cursor.fetchall():
        d = dict(zip(columns, row))
        if d.get('FullIncome') is not None:
            d['FullIncome'] = float(d['FullIncome'])
        results.append(d)
        
    return jsonify(results)

@vending_bp.delete('/api/v1/vendingmachines/<int:id>')
def delete_vending_machine(id):
    conn = get_connection()
    if not conn:
        return jsonify({'error': 'DB error'}), 500
    cursor = conn.cursor()
    cursor.execute("DELETE FROM VendingMachines WHERE MachineID = ?", id)
    conn.commit()
    return jsonify({'success': True})

@vending_bp.put('/api/v1/vendingmachines/<int:id>/unbind-modem')
def unlink_modem(id):
    # This is an emulation as per requirements
    return jsonify({'success': True, 'message': 'Модем успешно отвязан от аппарата.'})

@vending_bp.post('/api/v1/vendingmachines')
def create_vending_machine():
    return jsonify({'success': True, 'message': 'Создано успешно'})

@vending_bp.put('/api/v1/vendingmachines/<int:id>')
def update_vending_machine(id):
    return jsonify({'success': True, 'message': 'Обновлено успешно'})

@vending_bp.get('/api/v1/vendingmachines/<int:id>')
def get_vending_machine_by_id(id):
    conn = get_connection()
    if not conn:
        return jsonify({'error': 'DB error'}), 500
    cursor = conn.cursor()
    query = """
    SELECT 
        vm.MachineID as MachineId, vm.Location, vm.Model, pt.Name as PaymentName, vm.FullIncome,
        vm.SerialNumber, vm.InventoryNumber, vm.Manufacturer, vm.ManufactureDate,
        vm.DateOfCommissioning, vm.LastVerificationDate, vm.VerificationInterval,
        vm.ResourceHours, vm.DateOfNextFixing, vm.MaintenanceTimeHours,
        ms.Name as StatusName, c.Name as CountryName, vm.InventoryDate,
        us.FullName as LastCheckedByUserName,
        vm.MachineStatusID
    FROM VendingMachines vm
    LEFT JOIN PaymentType pt ON vm.PaymentTypeID = pt.PaymentTypeID
    LEFT JOIN MachineStatus ms ON vm.MachineStatusID = ms.StatusID
    LEFT JOIN Country c ON vm.CountryID = c.CountryID
    LEFT JOIN Users us ON vm.LastCheckedByUserID = us.UserID
    WHERE vm.MachineID = ?
    """
    cursor.execute(query, id)
    columns = [column[0] for column in cursor.description]
    row = cursor.fetchone()
    if row:
        d = dict(zip(columns, row))
        if d.get('FullIncome') is not None:
            d['FullIncome'] = float(d['FullIncome'])
        return jsonify(d)
    return jsonify({'error': 'Not found'}), 404
