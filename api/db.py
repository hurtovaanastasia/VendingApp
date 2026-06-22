import pyodbc

def get_connection():
    try:
        server_name = r"localhost\SQLEXPRESS01"
        conn_str = f"Driver={{SQL Server}};Server={server_name};Database=VendingNetwork;Trusted_Connection=yes;"
        conn = pyodbc.connect(conn_str)
        return conn
    except Exception as e:
        print(f"Connection error: {e}")
        return None
