INSERT INTO roles_table(nombre_rol) VALUES 
	('Administrador'),
	('Revisor'),
	('Practicante');
	
INSERT INTO responsables_table(nombre, rol_key) VALUES
	('Juan Duarte', 1),
	('Alice Bob', 2),
	('Camilo Roncancio',3);
	

INSERT INTO estados_table(nombre_estado) VALUES
	('Moroso'),
	('Evasor'),
	('Omiso'),
	('A tiempo');

SELECT * FROM roles_table;
SELECT * FROM responsables_table;
SELECT * FROM estados_table