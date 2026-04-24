parcial = float(input("Examen parcial: "))
final = float(input("Examen final: "))
p1 = float(input("Práctica 1: "))
p2 = float(input("Práctica 2: "))
p3 = float(input("Práctica 3: "))

# Promedio de las 2 mejores prácticas
prom_prac = (p1 + p2 + p3 - min(p1, p2, p3)) / 2

# Promedio final
prom_final = (parcial + final + prom_prac) / 3

# Clasificación
if prom_final >= 18:
    clasificacion = "Excelente"
elif prom_final >= 14:
    clasificacion = "Bueno"
elif prom_final >= 10:
    clasificacion = "Regular"
else:
    clasificacion = "Deficiente"

# Salida
print(f"Promedio de prácticas: {prom_prac:.2f}")
print(f"Promedio final: {prom_final:.2f}")
print(f"Clasificación: {clasificacion}")