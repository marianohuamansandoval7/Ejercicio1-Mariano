class Program {
    static void Main() {
        double saldo = 1000.00; // Saldo inicial
        int opcion = 0;
        do {
            Console.WriteLine("\n--- CAJERO AUTOMÁTICO ---");
            Console.WriteLine($"Saldo actual: ${saldo}");
            Console.WriteLine("1. Consultar saldo");
            Console.WriteLine("2. Depositar dinero");
            Console.WriteLine("3. Retirar dinero");
            Console.WriteLine("4. Salir");
            Console.Write("Seleccione una opción: ");
            
            if (int.TryParse(Console.ReadLine(), out opcion)) {
                if (opcion == 1) {
                    Console.WriteLine($"Su saldo es: ${saldo}");
                } else if (opcion == 2) {
                    Console.Write("Monto a depositar: ");
                    double deposito = double.Parse(Console.ReadLine());
                    saldo += deposito;
                    Console.WriteLine("Depósito exitoso.");
                }
            }
        } while (opcion != 4);
    }
}