# app/models.py
from pydantic import BaseModel

# Modelo de entrada
class RegistroEntrada(BaseModel):
    empleado_id: int
