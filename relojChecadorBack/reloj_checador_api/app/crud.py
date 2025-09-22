# app/crud.py
from datetime import date, datetime
from fastapi import HTTPException
from .db import get_db_connection

# Obtener el último registro del día
def get_registro_actual(cur, empleado_id):
    today = date.today().isoformat()
    cur.execute("""
        SELECT * FROM registros
        WHERE empleado_id = %s AND fecha = %s
        ORDER BY id DESC LIMIT 1
    """, (empleado_id, today))
    return cur.fetchone()

def procesar_checado(empleado_id: int):
    conn = get_db_connection()
    cur = conn.cursor()
    now = datetime.now()
    today = date.today().isoformat()

    try:
        # Verificar si el empleado existe
        cur.execute("SELECT * FROM empleados WHERE id = %s", (empleado_id,))
        empleado = cur.fetchone()
        if not empleado:
            raise HTTPException(
                status_code=404, detail="Empleado no encontrado")

        registro = get_registro_actual(cur, empleado_id)

        if not registro:
            cur.execute("""
                INSERT INTO registros (empleado_id, fecha, entrada1)
                VALUES (%s, %s, %s)
            """, (empleado_id, today, now))
            conn.commit()
            return {"message": "Entrada registrada", "hora": now.isoformat()}

        if registro["entrada1"] and not registro["salida_comida"]:
            cur.execute("UPDATE registros SET salida_comida = %s WHERE id = %s",
                        (now, registro["id"]))
            conn.commit()
            return {"message": "Salida a comer registrada", "hora": now.isoformat()}

        if registro["salida_comida"] and not registro["entrada_comida"]:
            cur.execute("UPDATE registros SET entrada_comida = %s WHERE id = %s",
                        (now, registro["id"]))
            conn.commit()
            return {"message": "Regreso de comida registrado", "hora": now.isoformat()}

        if registro["entrada_comida"] and not registro["salida_final"]:
            cur.execute("UPDATE registros SET salida_final = %s WHERE id = %s",
                        (now, registro["id"]))
            conn.commit()
            return {"message": "Salida final registrada", "hora": now.isoformat()}

        return {"message": "Ya se registraron todos los eventos del día"}

    finally:
        cur.close()
        conn.close()
