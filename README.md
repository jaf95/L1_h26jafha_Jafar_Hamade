# Wind chill-kalkylator – GIK299 Labb 1

Jafar Hamade (h26jafha)

## Reflektion - debuggern

Jag satte en breakpoint på rad 77 där wct räknas ut. Därefter körde jag programmet med F5 och skrev in 25 grader och 2,5 m/s. När programmet pausade visade Locals att vindhastighet var 9, alltså omräknad till km/h, medan wct fortfarande var 0 i Watch-fönstret. Efter F10 ändrades wct till 26.585988422186382, och när jag fortsatte stega gick programmet in i första if-blocket och hoppade över resten av kedjan.

En sak som överraskade mig var när jag skrev 13 m/s. Då stod vindhastighet som 46.800000000000004 i debuggern, fast det borde bli exakt 46,8. Det här beror på att double inte kan lagra alla decimaltal exakt. I utskriften syns det inte, eftersom ToString("F1") avrundar.

Det debuggern hjälper till med är att man ser vad variablerna innehåller, inte bara vad programmet skriver ut. Hade jag glömt bort omräkningen från m/s hade vindhastighet stått som 2,5 i stället för 9, och då hade jag märkt felet direkt.