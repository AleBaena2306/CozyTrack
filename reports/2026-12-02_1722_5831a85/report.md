# Cozy Track · informe de los bots de prueba

3116 carreras simuladas en 3.2 min reales · 12 jugadores por perfil · semilla 1234 · versión 0.0.41

Los bots juegan el juego real (misma física, IA, niveles, monedas, cofres y mejoras). Solo cambia quién pulsa: cada perfil tiene su precisión en las curvas, su tiempo de reacción, sus despistes y su forma de gastar.

## Alertas

- **Muro:** 1 bot(s) «Novato (6-8 años)» se atascan en el nivel 12 (25 intentos sin superarlo).
- **Muro:** 2 bot(s) «Novato (6-8 años)» se atascan en el nivel 10 (25 intentos sin superarlo).
- **Muro:** 3 bot(s) «Novato (6-8 años)» se atascan en el nivel 11 (25 intentos sin superarlo).
- **Muro:** 3 bot(s) «Novato (6-8 años)» se atascan en el nivel 13 (25 intentos sin superarlo).
- **Muro:** 1 bot(s) «Novato (6-8 años)» se atascan en el nivel 25 (25 intentos sin superarlo).
- **Muro:** 1 bot(s) «Novato (6-8 años)» se atascan en el nivel 16 (25 intentos sin superarlo).
- **Muro:** 1 bot(s) «Novato (6-8 años)» se atascan en el nivel 6 (25 intentos sin superarlo).
- **Quizá demasiado fácil:** un novato gana el nivel 19 en el 100 % de los intentos.
- **Quizá demasiado fácil:** un novato gana el nivel 24 en el 100 % de los intentos.
- **Poca emoción:** solo el 4 % de las carreras de «Novato (6-8 años)» en Snow acaban ajustadas (<1 s).
- **Poca emoción:** solo el 8 % de las carreras de «Experto» en Garden acaban ajustadas (<1 s).
- **Cofres desperdiciados:** «Casual» pierde el 29 % de los cofres por tener las ranuras y la cola llenas.
- **Cofres desperdiciados:** «Experto» pierde el 34 % de los cofres por tener las ranuras y la cola llenas.

## 1. Progresión (30 niveles)

| Perfil | Acaban el juego | Atascados | Horas medianas hasta el final | Carreras medianas | Monedas ganadas/h | Cofres/h | Anuncios/h |
|---|---|---|---|---|---|---|---|
| Novato (6-8 años) | 0/12 | 12 | — | 80.5 | 89 | 5.2 | 2.9 |
| Casual | 12/12 | 0 | 1.4 | 60.5 | 280 | 21.0 | 5.2 |
| Experto | 12/12 | 0 | 0.6 | 31.0 | 602 | 45.3 | 12.1 |

Intentos medianos para superar cada nivel y minutos de juego acumulados al superarlo (mediana). «Ganadas» = % de intentos en que gana al rival.

| Nivel | Mundo | Novato (6-8 años): intentos · min · gana | Casual: intentos · min · gana | Experto: intentos · min · gana |
|---|---|---|---|---|
| 1 | Playroom | 3.0 · 3 · 22 % | 1.0 · 0 · 63 % | 1.0 · 0 · 100 % |
| 2 | Playroom | 2.5 · 7 · 29 % | 1.0 · 2 · 75 % | 1.0 · 1 · 92 % |
| 3 | Playroom | 2.0 · 10 · 48 % | 1.0 · 5 · 67 % | 1.0 · 3 · 92 % |
| 4 | Playroom | 3.5 · 19 · 20 % | 2.0 · 7 · 46 % | 1.0 · 4 · 86 % |
| 5 | Playroom | 4.0 · 28 · 18 % | 2.0 · 9 · 48 % | 1.0 · 6 · 92 % |
| 6 | Playroom | 4.5 · 34 · 11 % | 1.0 · 11 · 75 % | 1.0 · 7 · 86 % |
| 7 | Playroom | 5.0 · 40 · 20 % | 2.5 · 14 · 36 % | 1.0 · 8 · 100 % |
| 8 | Playroom | 6.0 · 52 · 13 % | 1.5 · 17 · 57 % | 1.0 · 10 · 92 % |
| 9 | Playroom | 5.0 · 61 · 19 % | 1.5 · 21 · 52 % | 1.0 · 12 · 86 % |
| 10 | Playroom | 7.0 · 75 · 8 % | 2.0 · 23 · 60 % | 1.0 · 13 · 100 % |
| 11 | Playroom | 11.0 · 92 · 5 % | 1.0 · 25 · 60 % | 1.0 · 14 · 92 % |
| 12 | Playroom | 11.0 · 128 · 7 % | 2.0 · 29 · 48 % | 1.0 · 16 · 100 % |
| 13 | Playroom | 25.0 · 130 · 2 % | 1.0 · 32 · 30 % | 1.0 · 17 · 100 % |
| 14 | Playroom | 23.0 · 169 · 4 % | 2.0 · 34 · 34 % | 1.0 · 18 · 92 % |
| 15 | Garden | 7.0 · 182 · 14 % | 1.5 · 38 · 55 % | 1.0 · 19 · 100 % |
| 16 | Garden | 13.5 · 175 · 4 % | 1.0 · 41 · 67 % | 1.0 · 21 · 92 % |
| 17 | Garden | 4.0 · 182 · 25 % | 1.0 · 43 · 75 % | 1.0 · 22 · 100 % |
| 18 | Garden | 7.0 · 193 · 14 % | 1.5 · 45 · 39 % | 1.0 · 23 · 100 % |
| 19 | Garden | 1.0 · 195 · 100 % | 1.0 · 49 · 67 % | 1.0 · 24 · 92 % |
| 20 | Garden | 25.0 · 245 · 4 % | 1.5 · 53 · 50 % | 1.0 · 25 · 100 % |
| 21 | Garden | 16.0 · 275 · 6 % | 1.0 · 56 · 67 % | 1.0 · 27 · 92 % |
| 22 | Garden | 6.0 · 287 · 17 % | 1.5 · 57 · 55 % | 1.0 · 28 · 100 % |
| 23 | Garden | 3.0 · 292 · 33 % | 1.0 · 60 · 57 % | 1.0 · 29 · 100 % |
| 24 | Garden | 1.0 · 294 · 100 % | 1.0 · 67 · 46 % | 1.0 · 31 · 100 % |
| 25 | Snow | 25.0 · — · 0 % | 1.0 · 69 · 55 % | 1.0 · 32 · 86 % |
| 26 | Snow | — | 1.0 · 71 · 35 % | 1.0 · 33 · 92 % |
| 27 | Snow | — | 2.0 · 73 · 34 % | 1.0 · 34 · 100 % |
| 28 | Snow | — | 2.5 · 75 · 30 % | 1.0 · 35 · 86 % |
| 29 | Snow | — | 3.5 · 82 · 22 % | 1.0 · 36 · 100 % |
| 30 | Snow | — | 2.5 · 85 · 20 % | 1.0 · 38 · 100 % |

## 2. Sensación de carrera (game feel)

Media por carrera de niveles. «Final ajustado» = menos de 1 s con el rival; «paliza» = más de 5 s de ventaja; «sin opción» = más de 5 s detrás.

| Perfil | Mundo | Carreras | Salidas de pista | Curvas perfectas | Derrapes salvados | Adelantamientos | Le adelantan | Cambios de líder | Golpes recibidos | Objetos usados | % derrapando | Final ajustado | Paliza | Sin opción | Salida perfecta | Salida en falso |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| Novato (6-8 años) | Playroom | 994 | 0.17 | 6.68 | 0.25 | 5.1 | 6.5 | 3.9 | 0.72 | 2.6 | 0 % | 44 % | 0 % | 0 % | 28 % | 9 % |
| Novato (6-8 años) | Garden | 104 | 0.17 | 7.44 | 0.31 | 7.1 | 8.6 | 4.6 | 0.47 | 3.0 | 0 % | 28 % | 0 % | 0 % | 25 % | 7 % |
| Novato (6-8 años) | Snow | 25 | 0.76 | 0.48 | 0.12 | 7.7 | 9.6 | 3.2 | 0.56 | 3.0 | 0 % | 4 % | 0 % | 0 % | 36 % | 12 % |
| Casual | Playroom | 337 | 0.10 | 12.56 | 0.24 | 4.1 | 4.7 | 4.8 | 1.06 | 2.8 | 0 % | 71 % | 0 % | 0 % | 31 % | 7 % |
| Casual | Garden | 216 | 0.15 | 14.28 | 0.39 | 5.4 | 5.9 | 7.6 | 1.21 | 3.0 | 0 % | 73 % | 0 % | 0 % | 28 % | 12 % |
| Casual | Snow | 247 | 0.29 | 0.28 | 0.18 | 4.6 | 5.3 | 6.1 | 0.98 | 3.0 | 0 % | 58 % | 0 % | 0 % | 30 % | 9 % |
| Experto | Playroom | 180 | 0.04 | 19.78 | 0.09 | 1.7 | 1.8 | 1.9 | 1.02 | 1.3 | 0 % | 32 % | 1 % | 0 % | 85 % | 0 % |
| Experto | Garden | 123 | 0.05 | 23.16 | 0.12 | 1.3 | 1.4 | 1.7 | 0.98 | 1.0 | 0 % | 8 % | 3 % | 0 % | 89 % | 0 % |
| Experto | Snow | 77 | 0.14 | 0.30 | 0.10 | 2.6 | 2.6 | 3.8 | 1.29 | 1.8 | 0 % | 21 % | 0 % | 0 % | 83 % | 0 % |

## 3. Economía y recompensas

| Perfil | Monedas por carrera | Monedas gastadas en mejoras | Mejoras compradas al final | Vehículos al final | Cofres ganados | Cofres perdidos por ranuras llenas | Cofres abiertos | Cambios de coche |
|---|---|---|---|---|---|---|---|---|
| Novato (6-8 años) | 2.3 | 1039 | 10.1 | 8.6 | 13.0 | 0 % | 12.9 | 3.2 |
| Casual | 6.7 | 1322 | 14.7 | 10.8 | 33.1 | 29 % | 13.6 | 1.9 |
| Experto | 12.6 | 990 | 8.7 | 6.8 | 30.0 | 34 % | 9.7 | 0.0 |

## 4. Equilibrio de vehículos (contrarreloj de 2 vueltas, sin mejoras)

Diferencia de tiempo con la mediana de todos los coches (negativo = más rápido) y salidas de pista por carrera de un casual.

| Vehículo | Experto | Casual | Salidas (casual) |
|---|---|---|---|
| Gecko | -3.4 % | -3.5 % | 0.00 |
| Trike | -3.3 % | -3.0 % | 0.13 |
| Skate | -2.6 % | -3.1 % | 0.13 |
| Skateboard | -2.5 % | -2.5 % | 0.00 |
| GolfCart | -2.4 % | -2.2 % | 0.13 |
| Quad | -1.8 % | -2.2 % | 0.13 |
| EScooter | -1.5 % | -1.7 % | 0.00 |
| Hopper | -1.3 % | -1.0 % | 0.25 |
| Vespino | -1.0 % | -0.9 % | 0.00 |
| Mower | -0.6 % | -1.3 % | 0.00 |
| Stroller | -1.3 % | -0.5 % | 0.50 |
| Snowmobile | -0.9 % | +0.0 % | 0.13 |
| Dart | -0.8 % | +0.0 % | 0.13 |
| Tram | 0.0 % | -0.6 % | 0.13 |
| Cart | -0.5 % | -0.1 % | 0.00 |
| Moto | -0.6 % | +0.3 % | 0.13 |
| Taxi | +0.2 % | +0.2 % | 0.13 |
| Ambulance | +0.7 % | -0.2 % | 0.13 |
| Bike | -0.3 % | +0.9 % | 0.13 |
| HotDog | +0.9 % | -0.1 % | 0.00 |
| Forklift | -0.1 % | +0.9 % | 0.25 |
| Wheelbarrow | +0.1 % | +0.8 % | 0.13 |
| Bumper | +0.3 % | +0.7 % | 0.00 |
| Tractor | -0.1 % | +1.1 % | 0.13 |
| Monster | +1.3 % | -0.1 % | 0.00 |
| Train | +0.6 % | +0.8 % | 0.25 |
| Digger | +1.4 % | +1.6 % | 0.00 |
| Camper | +1.4 % | +1.8 % | 0.00 |
| Rocket | +1.0 % | +2.7 % | 0.25 |
| Bathtub | +1.2 % | +2.8 % | 0.25 |
| IceCream | +2.7 % | +1.5 % | 0.13 |
| Rhino | +0.9 % | +3.5 % | 0.38 |
| FireTruck | +1.8 % | +2.9 % | 0.13 |
| Hover | +2.9 % | +2.2 % | 0.13 |
| Sled | +2.0 % | +4.2 % | 0.38 |
| Bus | +3.1 % | +4.7 % | 0.13 |

## 5. Supervivencia

| Perfil | Carreras | Gana | Top 2 (cofre) | Eliminado en la vuelta 1 | Salidas de pista |
|---|---|---|---|---|---|
| Novato (6-8 años) | 30 | 17 % | 60 % | 27 % | 0.30 |
| Casual | 30 | 47 % | 90 % | 3 % | 0.10 |
| Experto | 30 | 90 % | 97 % | 3 % | 0.00 |

## 6. Errores y avisos del juego durante las pruebas

Ninguno.

---
Perfiles: **Novato** (curvas al 83 % del límite, reacciona en 0,38 s, suelta tarde en el 9 % de las curvas, apenas cambia de carril, usa los objetos al azar), **Casual** (88 %, 0,27 s, 4 %), **Experto** (95 %, 0,16 s, 1 %, busca el rebufo y usa los objetos en buen momento). Entre carreras abren cofres, ven anuncios para abrirlos antes (máx. 8 al día), compran mejoras y a veces juegan carreras libres cuando se atascan.
