using DesafioPOO.Models;

Smartphone nokia = new Nokia(numero: "(71)99999-9999",
modelo: "Lumia", imei: "1111111", memoria: 64);
Smartphone iphone = new Iphone(numero: "(71)98888-8888",
modelo: "Iphone16", imei: "2222222", memoria: 128);

Console.WriteLine("Smartphone Nokia:");
nokia.Ligar(iphone.Numero);
nokia.ReceberLigacao();

Console.WriteLine("Smartphone Iphone:");
iphone.Ligar(nokia.Numero);
iphone.ReceberLigacao();