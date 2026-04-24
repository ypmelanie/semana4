edad = int(input("Ingresa tu edad: "))

if edad >= 18:
    print("Acceso permitido. Bienvenido.")
else:
    faltan = abs(18 - edad)
    print("Acceso denegado")
    print(f"Te faltan {faltan} años para poder acceder")