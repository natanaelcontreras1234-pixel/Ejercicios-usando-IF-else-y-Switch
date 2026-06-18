//1.Número positivo, negativo o cero 
//Escribe un programa que solicite un número al usuario y determine si es positivo,
//negativo o cero.

//Console.Write("Ingrese un numero_ ");
//int numero = int.Parse(Console.ReadLine());

//if (numero == 0 )
//{
//    Console.WriteLine("El numero es cero");
//}
//else if (numero > 0)
//{
//    Console.WriteLine("El numero es Positivo");

//}
//else
//{
//    Console.WriteLine("El numero es negativo");
//}

//2.Número par o impar 
//Pide al usuario que ingrese un número entero y determina si es par o impar.


//Console.Write("Ingrese un numero_ ");
//int numero = int.Parse(Console.ReadLine());

//if (numero % 2 == 0)
//{
//    Console.WriteLine("El numero es par");
//}
//else
//{
//    Console.WriteLine("El numero es impar");

//}


//3.Mayor de edad 
//Solicita la edad de una persona e imprime si es mayor o menor de edad (mayor de 
//18 años).

//Console.WriteLine("ingrese su edad");
//int edad = int.Parse(Console.ReadLine());

//if (edad >= 18)
//{
//    Console.WriteLine("Eres mayor de edad");
//}
//else
//{
//    Console.WriteLine("Eres menor de edad");

//}

//4.Múltiplo de 5 
//Escribe un programa que pida un número y determine si es múltiplo de 5.

//Console.WriteLine("ingrese el numero");
//int n1 = int.Parse(Console.ReadLine());

//if (n1 % 5 == 0)
//{
//    Console.WriteLine("El numero es multiplo de 5");
//}
//else
//{
//    Console.WriteLine("El numero no es multiplo de 5");

//}

//5.Descuento por edad 
//Un cine ofrece un descuento del 50% a personas mayores de 60 años. Solicita la 
//edad del usuario y determina si aplica para el descuento.

//Console.WriteLine("Ingese su edas para saber si aplica el descuento");
//int edad = int.Parse(Console.ReadLine());

//if (edad >= 60)
//{
//    Console.WriteLine("Cumple el requisito para el 50% de descuento mi jefe");
//}
//else
//{
//    Console.WriteLine("No cumples con la edad necesaria para el descuento vuelve dentro de unos anos");

//}

//6.Calificación aprobatoria
//Solicita la calificación de un estudiante (0-100) y determina si aprobó (mínimo 60) o 
//reprobó. 

//Console.WriteLine("Ingrese su nota__ ");
//double nota = double.Parse(Console.ReadLine());

//if (nota >= 60)
//{
//    Console.WriteLine("aprovado");
//}
//else
//{
//    Console.WriteLine("Reprovado");

//}

//7.Día de la semana 
//Escribe un programa que solicite un número del 1 al 7 y muestre el día de la 
//semana correspondiente (1 es lunes, 7 es domingo).

////int dia;
////Console.WriteLine("Ingrese el numeor de dia de la semana");
////dia = int.Parse(Console.ReadLine());

////switch (dia)
////{
////    case 1:
////        Console.WriteLine("Lunes");
////        break;
////    case 2:
////        Console.WriteLine("Marte");
////        break;
////    case 3:
////        Console.WriteLine("Miercoles");
////        break;
////    case 4:
////        Console.WriteLine("Jueves");
////        break;
////    case 5:
////        Console.WriteLine("viernes");
////        break;
////    case 6:
////        Console.WriteLine("Sabado , dia del se;or");
////        break;
////    case 7:
////        Console.WriteLine("domingo");
////        break;
////    default:
////        Console.WriteLine("Dia invalido");
////        break;
////}

//8.Número mayor entre dos 
//Pide al usuario que ingrese dos números y determina cuál es el mayor o si son 
//iguales.

//Console.WriteLine("Ingrese el primer numero");
//double n1 = double.Parse(Console.ReadLine());

//Console.WriteLine("Ingrese el segundo numero");
//double n2 = double.Parse(Console.ReadLine());

//if (n1 > n2)
//{
//    Console.WriteLine($"El mayor es {n1}");
//}
//else
//{
//    Console.WriteLine($"El mayor es {n2}");

//}

//9.Mayor entre tres números 
//Pide al usuario tres números y muestra el mayor de ellos.


//Console.WriteLine("Ingrese el primer numero");
//double n1 = double.Parse(Console.ReadLine());

//Console.WriteLine("Ingrese el segundo numero");
//double n2 = double.Parse(Console.ReadLine());

//Console.WriteLine("Ingrese el segundo numero");
//double n3 = double.Parse(Console.ReadLine());

//if (n1 > n2 && n1 > n3)
//{
//    Console.WriteLine($"El mayor es {n1}");
//}
//else if (n2 > n1 && n2 > n3)
//{
//    Console.WriteLine($"El mayor es {n2}");
//}
//else
//{
//    Console.WriteLine($"El mayor es {n3}");

//}

//10.Clasificación de ángulos 
//Solicita al usuario el valor de un ángulo en grados y determina si es agudo (<90°),
//recto (90°), obtuso (> 90° y < 180°) o llano (180°).


//Console.WriteLine("Ingrese el angulo-");
//int angulo = int.Parse(Console.ReadLine());

//if (angulo < 90)
//{
//    Console.WriteLine("Ángulo agudo.");
//}
//else if (angulo == 90)
//{
//    Console.WriteLine("Ángulo recto.");
//}
//else if (angulo > 90 && angulo < 180)
//{
//    Console.WriteLine("Ángulo obtuso.");
//}
//else if (angulo == 180)
//{
//    Console.WriteLine("Ángulo llano.");
//}
//else
//{
//    Console.WriteLine("Otro tipo de ángulo.");
//}

//11.Cálculo de impuestos 
//Pide al usuario su salario mensual y aplica los siguientes impuestos: 
//○ Menos de 10,000: 0 %
//○ Entre 10,000 y 30,000: 10 %
//○ Más de 30,000: 20 %

//Console.WriteLine("Ingrese el salario mensual-");
//int salario = int.Parse(Console.ReadLine());

//if (salario < 10000)
//{
//    Console.WriteLine("Impuesto del 0%. Salario neto: " + salario);
//}
//else if (salario >= 10000 && salario <= 30000)
//{
//    Console.WriteLine("Impuesto del 10%. Salario neto: " + (salario * 0.9));
//}
//else
//{
//    Console.WriteLine("Impuesto del 20%. Salario neto: " + (salario * 0.8));
//}


//12.Clasificación de números 
//Pide al usuario tres números y determina si son todos positivos, todos negativos,
//mixtos o si hay ceros.

//Console.WriteLine("Ingrese el primer número-");
//int x = int.Parse(Console.ReadLine());

//Console.WriteLine("Ingrese el segundo número-");
//int y = int.Parse(Console.ReadLine());

//Console.WriteLine("Ingrese el tercer número-");
//int z = int.Parse(Console.ReadLine());

//if (x == 0 || y == 0 || z == 0)
//{
//    Console.WriteLine("Hay ceros.");
//}
//else if (x > 0 && y > 0 && z > 0)
//{
//    Console.WriteLine("Todos son positivos.");
//}
//else if (x < 0 && y < 0 && z < 0)
//{
//    Console.WriteLine("Todos son negativos.");
//}
//else
//{
//    Console.WriteLine("Son mixtos.");
//}

//13.Verificación de año bisiesto 
//Solicita al usuario un año y determina si es bisiesto o no. (Es bisiesto si es divisible 
//por 4, pero no por 100, salvo que también sea divisible por 400). 


//Console.WriteLine("Ingrese el año-");
//int anio = int.Parse(Console.ReadLine());

//if ((anio % 4 == 0 && anio % 100 != 0) || (anio % 400 == 0))
//{
//    Console.WriteLine("Es un año bisiesto.");
//}
//else
//{
//    Console.WriteLine("No es un año bisiesto.");
//}


//14. Conversión de calificaciones 
//Solicita la calificación numérica de un estudiante (0-100) y conviértela en una letra: 
//○ 90 - 100: A
//○ 80-89: B
//○ 70-79: C
//○ 60-69: D
//○ 0-59: F

//Console.WriteLine("Ingrese la calificación numérica-");
//int califLetra = int.Parse(Console.ReadLine());

//switch (califLetra)
//{
//    case >= 90 and <= 100:
//        Console.WriteLine("Letra: A");
//        break;
//    case >= 80 and < 90:
//        Console.WriteLine("Letra: B");
//        break;
//    case >= 70 and < 80:
//        Console.WriteLine("Letra: C");
//        break;
//    case >= 60 and < 70:
//        Console.WriteLine("Letra: D");
//        break;
//    case >= 0 and < 60:
//        Console.WriteLine("Letra: F");
//        break;
//    default:
//        Console.WriteLine("Calificación fuera de rango.");
//        break;
//}


//15. Comparación de tres longitudes 
//Solicita tres números que representan longitudes y determina si pueden formar un 
//triángulo (la suma de dos lados debe ser mayor que el tercero). 

//Console.WriteLine("Ingrese el primer lado-");
//int lado1 = int.Parse(Console.ReadLine());

//Console.WriteLine("Ingrese el segundo lado-");
//int lado2 = int.Parse(Console.ReadLine());

//Console.WriteLine("Ingrese el tercer lado-");
//int lado3 = int.Parse(Console.ReadLine());

//if ((lado1 + lado2 > lado3) && (lado1 + lado3 > lado2) && (lado2 + lado3 > lado1))
//{
//    Console.WriteLine("Pueden formar un triángulo.");
//}
//else
//{
//    Console.WriteLine("No pueden formar un triángulo.");
//}



//16. Calculadora de descuentos 
//Solicita el precio de un producto y aplica descuentos según el monto: 
//○ Menos de $50: sin descuento 
//○ Entre $50 y $100: 5 %
//○ Más de $100: 10 %

//Console.WriteLine("Ingrese el precio del producto-");
//int precio = int.Parse(Console.ReadLine());

//if (precio < 50)
//{
//    Console.WriteLine("Sin descuento , precio final: " + precio);
//}
//else if (precio >= 50 && precio <= 100)
//{
//    Console.WriteLine("Descuento del 5%  ,precio final: " + (precio * 0.95));
//}
//else
//{
//    Console.WriteLine("Descuento del 10 ,  precio final: " + (precio * 0.90));
//}


//17.Tipo de triángulo 
//Pide tres longitudes y determina si el triángulo es equilátero, isósceles o escaleno. 

//Console.WriteLine("Ingrese el primer lado-");
//int t1 = int.Parse(Console.ReadLine());

//Console.WriteLine("Ingrese el segundo lado-");
//int t2 = int.Parse(Console.ReadLine());

//Console.WriteLine("Ingrese el tercer lado-");
//int t3 = int.Parse(Console.ReadLine());

//if ((t1 + t2 > t3) && (t1 + t3 > t2) && (t2 + t3 > t1))
//{
//    if (t1 == t2 && t2 == t3)
//    {
//        Console.WriteLine("Es un triángulo equilátero");
//    }
//    else if (t1 == t2 || t1 == t3 || t2 == t3)
//    {
//        Console.WriteLine("Es un triángulo isósceles");
//    }
//    else
//    {
//        Console.WriteLine("Es un triángulo escaleno");

//    }
//}




//18. Evaluación de temperatura 
//Solicita la temperatura en grados Celsius e imprime un mensaje dependiendo del 
//valor: 
//○ Menos de 0°C: “Hace mucho frío” 
//○ Entre 0°C y 20°C: “Clima fresco” 
//○ Entre 21°C y 30°C: “Clima agradable” 
//○ Más de 30°C: “Hace mucho calor” 

//Console.WriteLine("Ingrese la temperatura en grados-");
//int temp = int.Parse(Console.ReadLine());

//if (temp < 0)
//{
//    Console.WriteLine("Hace mucho frío");
//}
//else if (temp >= 0 && temp <= 20)
//{
//    Console.WriteLine("Clima fresco");
//}
//else if (temp >= 21 && temp <= 30)
//{
//    Console.WriteLine("Clima agradable");
//}
//else
//{
//    Console.WriteLine("Hace mucho calor");
//}



//19. Conversión de horas a turnos 
//Pide la hora (0-23) y determina si es "Mañana" (6-11), "Tarde" (12-17), "Noche" 
//(18-23) o "Madrugada" (0-5). 

//Console.WriteLine("Ingrese la hora (0-23)-");
//int hora = int.Parse(Console.ReadLine());

//switch (hora)
//{
//    case >= 6 and <= 11:
//        Console.WriteLine("Mañana");
//        break;
//    case >= 12 and <= 17:
//        Console.WriteLine("Tarde");
//        break;
//    case >= 18 and <= 23:
//        Console.WriteLine("Noche");
//        break;
//    case >= 0 and <= 5:
//        Console.WriteLine("Madrugada");
//        break;
//    default:
//        Console.WriteLine("Hora no válida.");
//        break;
//}


//20. Clasificación de IMC 
//Solicita el peso (kg) y la altura (m) de una persona, calcula su Índice de Masa 
//Corporal (IMC = peso / altura²) y clasifícalo: 
//○ < 18.5: Bajo peso 
//○ 18.5-24.9: Normal
//○ 25-29.9: Sobrepeso
//○ 30 o más: Obesidad

Console.WriteLine("Ingrese el peso en kg-");
int peso = int.Parse(Console.ReadLine());

Console.WriteLine("Ingrese la altura en centímetros (ej: 175)-");
int altura = int.Parse(Console.ReadLine());


int imc = (peso * 10000) / (altura * altura);


if (imc < 18)
{
    Console.WriteLine("Bajo peso");
}
else if (imc >= 18 && imc <= 24)
{
    Console.WriteLine("Normal");
}
else if (imc >= 25 && imc <= 29)
{
    Console.WriteLine("Sobrepeso");
}
else
{
    Console.WriteLine("Obesidad");
}