-- Crea el usuario y las bases para desarrollo local. Se ejecuta una vez como postgres.
-- La contraseña coincide con appsettings.Development.json y solo sirve en tu equipo.
CREATE ROLE rastreo LOGIN PASSWORD 'rastreo_local';
CREATE DATABASE rastreo OWNER rastreo;
CREATE DATABASE rastreo_pruebas OWNER rastreo;
