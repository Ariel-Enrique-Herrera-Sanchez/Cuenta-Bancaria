// ==========================================
// PROGRAMA PRINCIPAL
// ==========================================

using Libre;

CuentaBancaria cuenta1 = new CuentaBancaria("L456565", "Ariel ", 500);
CuentaBancaria cuenta2 = new CuentaBancaria("456565", "Jose", 1000);

// Mostrar estado inicial
cuenta1.MostrarEstado();    

// Probar ingreso y retiro 
cuenta1.Ingresar(-50); 
cuenta1.Ingresar(200); 
cuenta1.Retirar(100); 
cuenta1.Retirar(900); 

//  Bloquear la cuenta y probar operación
cuenta1.Bloquear();
cuenta1.Ingresar(50); // No deja porque está bloqueada
cuenta1.MostrarEstado();



