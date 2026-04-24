
prom = float(input("Ingresa el promedio (0-20): "))

if prom < 0 or prom > 20:
    print("Valor inválido")
elif prom <= 5:
    print("Deficiente")
elif prom <= 10:
    print("Regular")
elif prom <= 14:
    print("Bueno")
else:
    print("Excelente")