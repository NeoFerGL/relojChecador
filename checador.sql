CREATE DATABASE IF NOT EXISTS checador;
USE checador;

-- Tabla empleados
CREATE TABLE IF NOT EXISTS empleados (
    id INT AUTO_INCREMENT PRIMARY KEY,
    nombre VARCHAR(100) NOT NULL,
    qr_code VARCHAR(255) UNIQUE NOT NULL
);

-- Tabla registros
CREATE TABLE IF NOT EXISTS registros (
    id INT AUTO_INCREMENT PRIMARY KEY,
    empleado_id INT NOT NULL,
    fecha DATE NOT NULL,
    entrada1 DATETIME,
    salida_comida DATETIME,
    entrada_comida DATETIME,
    salida_final DATETIME,
    FOREIGN KEY (empleado_id) REFERENCES empleados(id) ON DELETE CASCADE
);

INSERT INTO empleados (nombre, qr_code) VALUES ('Juan Pérez', 'qr12345');
