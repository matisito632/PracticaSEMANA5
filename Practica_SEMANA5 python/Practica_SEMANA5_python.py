import math

def ejer1():
    precio = float(input("Ingrese el precio base del producto: "))

    print("\nSeleccione el tipo de descuento:")
    print("[1] Estudiante - 10%")
    print("[2] Empleado - 15%")
    print("[3] Cliente frecuente - 20%")

    codigo = int(input("Opcion elegida: "))

    if codigo == 1:
        descuento = 0.10
        tipo = "Estudiante"
    elif codigo == 2:
        descuento = 0.15
        tipo = "Empleado"
    elif codigo == 3:
        descuento = 0.20
        tipo = "Cliente frecuente"
    else:
        descuento = 0
        tipo = "Sin descuento"
        print("Codigo invalido. No se aplicara descuento.")

    precio_con_descuento = precio * (1 - descuento)

    if precio > 500:
        print("Bonificacion adicional del 5% por monto elevado.")
        precio_con_descuento *= 0.95

    print(f"\nTipo de cliente: {tipo}")
    print(f"Precio final a pagar: {precio_con_descuento:.2f}")


def ejer2():
    nota = int(input("Ingrese la nota (0 - 20): "))

    if nota < 0 or nota > 20:
        print("Error: la nota debe estar entre 0 y 20.")
    else:
        if nota <= 10:
            mensaje = "Desaprobado"
        elif nota <= 13:
            mensaje = "Regular"
        elif nota <= 17:
            mensaje = "Bueno"
        else:
            mensaje = "Excelente"

        print("Clasificacion:", mensaje)

        if nota >= 14 and nota % 2 == 0:
            print("Buen desempeno con nota par")

        if nota < 11 and nota % 2 != 0:
            print("Necesita reforzar")

        raiz = math.sqrt(nota)
        cubo = math.pow(nota, 3)

        print(f"Raiz cuadrada: {raiz:.1f}")
        print(f"Potencia al cubo: {cubo}")


ejer1()
