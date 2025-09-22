from fastapi import FastAPI, HTTPException
from datetime import datetime, date
from app.models import RegistroEntrada
from app.crud import procesar_checado

app = FastAPI()

# Ruta POST /check
@app.post("/check")
def registrar_checado(datos: RegistroEntrada):
    return procesar_checado(datos.empleado_id)
