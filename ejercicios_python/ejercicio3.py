peso = float(input("INGRESE EL PESO EN KG: "))
estatura = float(input("INGRESE LA ESTATURA EN METROS: "))

imc = peso / (estatura ** 2)
imc_red = round(imc, 2)

print(f"IMC: {imc_red}")

if imc < 18.5:
    print("bajo peso")
elif imc < 25:
    print("normal")
elif imc < 30:
    print("sobre peso")
else:
    print("obesidad")