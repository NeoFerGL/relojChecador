# ⏰ Reloj Checador: Control de Asistencia  

## 🎯 Descripción General  

**Reloj Checador** es un sistema diseñado para **gestionar y registrar la asistencia de empleados**.  
Permite registrar:  

- ✅ Entrada inicial  
- ✅ Salida para comida  
- ✅ Regreso de comida  
- ✅ Salida final de la jornada  

Además, está preparado para en el futuro **usar códigos QR/Barcode** que faciliten el registro con cámaras de smartphones.  

---

## 🗂️ Estructura del Proyecto  

- **Backend**: `reloj_checador_api/` *(FastAPI + MySQL)*  
  - Endpoints para registrar entradas y salidas  
  - Conexión a base de datos MySQL  
  - Validación de empleados y control de registros de asistencia  

- **Frontend**: `reloj_checador_front/` *(C# WinForms)*  
  - Pantalla principal con campo para ID del empleado  
  - Botón de **checar asistencia** conectado al backend  
  - Visualización de fecha, hora y mensajes de confirmación  

---

## 🛠️ Tecnologías  

- **Backend**: FastAPI, Uvicorn, SQLAlchemy, MySQL  
- **Frontend**: C# (Windows Forms, .NET Framework)  
- **Base de Datos**: MySQL (XAMPP en desarrollo / Railway en producción)  
- **Futuro**: Generación y lectura de QR  

---

## 📸 Capturas de Pantalla  

### 1. Interfaz en C# WinForms  

<img src="https://github.com/user-attachments/assets/97e03465-9132-4f30-8e26-02d442f822ed" width="400">  

---

## 🔑 Funcionalidades  

- Registro de **entrada/salida** con fecha y hora exacta  
- Validación de IDs existentes en la base de datos  
- Manejo de errores y mensajes claros para el usuario  
- Preparado para **integrar QR/barcode**  

---

## 🚀 Instalación y Uso  

### 🔹 Backend (FastAPI)  
1. Crear entorno virtual  
   ```bash
   python -m venv venv
   venv\Scripts\activate   # En Windows
   ```
2. Instalar FastAPI
   [https://fastapi.tiangolo.com/](https://fastapi.tiangolo.com/)

3. Correr servidor  
   ```bash
   fastapi dev main.py
   ```

### 🔹 Frontend (C#)  
1. Abrir `reloj_checador_front/` en Visual Studio  
2. Configurar la URL de la API en `Form1.cs` (`http://localhost:8000/check`)  
3. Ejecutar el proyecto  

---

## 🙌 Créditos
Este proyecto fue desarrollado por:

- **Daniel López Ramos**  
- **Bruno Ocampo Delgado**
- **Diana Arely Flores Solis**
- **Fernando Garza de la Luz**
