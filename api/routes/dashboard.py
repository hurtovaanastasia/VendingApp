from flask import Blueprint, jsonify, request
from db import get_connection
import datetime

dashboard_bp = Blueprint('dashboard', __name__)

@dashboard_bp.get('/api/v1/dashboard/efficiency')
def get_efficiency():
    conn = get_connection()
    if not conn: return jsonify({})
    cursor = conn.cursor()
    cursor.execute("SELECT COUNT(*) FROM VendingMachines")
    total = cursor.fetchone()[0]
    cursor.execute("SELECT COUNT(*) FROM VendingMachines WHERE MachineStatusID = 1")
    working = cursor.fetchone()[0]
    eff = (working / total * 100) if total > 0 else 0
    return jsonify({'TotalMachines': total, 'WorkingMachines': working, 'EfficiencyPercent': round(eff, 2)})

@dashboard_bp.get('/api/v1/dashboard/network-state')
def get_network_state():
    conn = get_connection()
    if not conn: return jsonify([])
    cursor = conn.cursor()
    cursor.execute("""
        SELECT ms.Name, COUNT(vm.MachineID) 
        FROM MachineStatus ms 
        LEFT JOIN VendingMachines vm ON ms.StatusID = vm.MachineStatusID
        GROUP BY ms.Name
    """)
    results = [{'StatusName': row[0], 'Count': row[1]} for row in cursor.fetchall()]
    return jsonify(results)

@dashboard_bp.get('/api/v1/dashboard/sales-dynamics')
def get_sales_dynamics():
    days = request.args.get('days', default=10, type=int)
    conn = get_connection()
    if not conn: return jsonify([])
    cursor = conn.cursor()
    cursor.execute(f"""
        SELECT CAST(SaleDateTime AS DATE), SUM(SaleSum), SUM(Quantity)
        FROM Sales
        GROUP BY CAST(SaleDateTime AS DATE)
        ORDER BY CAST(SaleDateTime AS DATE) DESC
    """)
    # Limit to 'days' logically or return all (we have small data)
    rows = cursor.fetchall()
    results = []
    for row in rows[:days]:
        date_str = row[0].strftime('%Y-%m-%dT00:00:00') if hasattr(row[0], 'strftime') else str(row[0])
        results.append({
            'Date': date_str,
            'TotalAmount': float(row[1]) if row[1] else 0,
            'TotalQuantity': int(row[2]) if row[2] else 0
        })
    results.reverse()
    return jsonify(results)

@dashboard_bp.get('/api/v1/dashboard/summary')
def get_summary():
    conn = get_connection()
    if not conn: return jsonify({})
    cursor = conn.cursor()
    cursor.execute("SELECT SUM(FullIncome) FROM VendingMachines")
    money = cursor.fetchone()[0] or 0
    cursor.execute("SELECT COUNT(*) FROM VendingMachines")
    total = cursor.fetchone()[0] or 0
    return jsonify({
        'MoneyInMachines': float(money),
        'ChangeInMachines': float(money * 0.1), # mock
        'RevenueToday': 15000.0, # mock for demo
        'RevenueYesterday': 14200.0, # mock for demo
        'ServicedToday': 2,
        'ServicedYesterday': 3,
        'TotalMachines': total
    })
