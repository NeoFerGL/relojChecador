# app/db.py
import pymysql
import os
from dotenv import load_dotenv

# Conexión a BD MySQL
def get_db_connection():
    return pymysql.connect(
        host="localhost",
        user="root",             # Cambia si usas otro usuario
        password="",             # Agrega tu contraseña si es necesario
        database="checador",
        cursorclass=pymysql.cursors.DictCursor
    )
