# Evidencia de métodos de cálculo — FINATECH

## 1. Objetivo

Verificar manualmente los cinco métodos implementados en `App_Code\Calculo` frente a los valores que produce el sistema (`CalculadoraTIE` + estrategias de amortización), usando un dataset común y una tolerancia explícita.

No se modificó código. Esta evidencia acompaña al script `Database\datos_prueba_evidencia_metodos.sql`, que inserta un préstamo por método con 12 cuotas cada uno.

## 2. Dataset común

| Parámetro | Valor | Comentario |
| :--- | :--- | :--- |
| Monto aprobado / capital `P` | `10000.00` | Igual para los 5 métodos |
| Tasa anual `t` | `12.00 %` | Tasa fija |
| Plazo | `12` meses | — |
| Periodicidad | `MENSUAL` | `MesesPorPeriodo = 1`, `PeriodosPorAnio = 12` |
| Tasa periódica nominal `i` | `0.01` | `(12 / 100) / 12` |
| Fecha de inicio | `2026-01-15` | Fecha de desembolso |
| Primera cuota | `2026-02-15` | `fecha_inicio.AddMonths(1)` |
| Última cuota | `2027-01-15` | `fecha_inicio.AddMonths(12)` |
| Comisión y gastos | `0.00` | Aísla el costo financiero puro |
| Neto desembolsado | `10000.00` | `monto_aprobado - comisión - gastos` |

Fuentes: `MetodoCalculoPrestamo.vb:50-56`, `MetodoCalculoPrestamo.vb:74-94`, `CalculadoraTIE.vb:30`.

## 3. Convenciones de cálculo manual

- Redondeo comercial: `Math.Round(valor, 2, MidpointRounding.AwayFromZero)` en cada interes, capital y cuota (`MetodoCalculoPrestamo.vb:96-98`).
- La última cuota absorbe el residuo: `capital = saldo` y `cuota = capital + interes`, por lo que la cuota final puede diferir de la referencia en centavos.
- `saldo = saldo - capital`, con piso `0.00`.
- La TIE se calcula como TIR periódica por bisección sobre `-neto` en `t=0` y las 12 cuotas, y luego se anualiza: `(1 + tir_periodica)^12 - 1` (`CalculadoraTIE.vb:64-113`). Se reporta en porcentaje con 4 decimales.
- Tolerancia adoptada para esta evidencia: montos `±0.01`, TIE `±0.01` puntos porcentuales.

---

## 4. MetodoFrances — cuota fija

Fórmula (`MetodoFrances.vb:17-24`):

```text
cuota_ref = P * i / (1 - (1 + i)^(-n))
          = 10000 * 0.01 / (1 - 1.01^(-12))
          = 888.487886783416 -> 888.49
interes_k = REDONDEAR(saldo_anterior * i)
capital_k = cuota_ref - interes_k       (k < 12)
capital_12 = saldo_anterior
cuota_12 = capital_12 + interes_12
```

| # | Vencimiento | Cuota | Interés | Capital | Saldo |
| --: | :--- | ---: | ---: | ---: | ---: |
| 1 | 2026-02-15 | 888.49 | 100.00 | 788.49 | 9211.51 |
| 2 | 2026-03-15 | 888.49 | 92.12 | 796.37 | 8415.14 |
| 3 | 2026-04-15 | 888.49 | 84.15 | 804.34 | 7610.80 |
| 4 | 2026-05-15 | 888.49 | 76.11 | 812.38 | 6798.42 |
| 5 | 2026-06-15 | 888.49 | 67.98 | 820.51 | 5977.91 |
| 6 | 2026-07-15 | 888.49 | 59.78 | 828.71 | 5149.20 |
| 7 | 2026-08-15 | 888.49 | 51.49 | 837.00 | 4312.20 |
| 8 | 2026-09-15 | 888.49 | 43.12 | 845.37 | 3466.83 |
| 9 | 2026-10-15 | 888.49 | 34.67 | 853.82 | 2613.01 |
| 10 | 2026-11-15 | 888.49 | 26.13 | 862.36 | 1750.65 |
| 11 | 2026-12-15 | 888.49 | 17.51 | 870.98 | 879.67 |
| 12 | 2027-01-15 | 888.47 | 8.80 | 879.67 | 0.00 |
| **Total** | — | **10661.86** | **661.86** | **10000.00** | **0.00** |

Comprobación: `Σ capital = 10000.00`, `Σ cuotas = total_pagar = 10661.86`, saldo final `0.00`.

---

## 5. MetodoAleman — capital fijo

Fórmula (`MetodoAleman.vb:17-21`, `MetodoAleman.vb:27-38`):

```text
capital_fijo = REDONDEAR(P / n) = REDONDEAR(10000 / 12) = 833.33
cuota_ref = capital_fijo + REDONDEAR(P * i) = 833.33 + 100.00 = 933.33
interes_k = REDONDEAR(saldo_anterior * i)
capital_k = capital_fijo       (k < 12)
capital_12 = saldo_anterior
cuota_k = capital_k + interes_k
```

| # | Vencimiento | Cuota | Interés | Capital | Saldo |
| --: | :--- | ---: | ---: | ---: | ---: |
| 1 | 2026-02-15 | 933.33 | 100.00 | 833.33 | 9166.67 |
| 2 | 2026-03-15 | 925.00 | 91.67 | 833.33 | 8333.34 |
| 3 | 2026-04-15 | 916.66 | 83.33 | 833.33 | 7500.01 |
| 4 | 2026-05-15 | 908.33 | 75.00 | 833.33 | 6666.68 |
| 5 | 2026-06-15 | 900.00 | 66.67 | 833.33 | 5833.35 |
| 6 | 2026-07-15 | 891.66 | 58.33 | 833.33 | 5000.02 |
| 7 | 2026-08-15 | 883.33 | 50.00 | 833.33 | 4166.69 |
| 8 | 2026-09-15 | 875.00 | 41.67 | 833.33 | 3333.36 |
| 9 | 2026-10-15 | 866.66 | 33.33 | 833.33 | 2500.03 |
| 10 | 2026-11-15 | 858.33 | 25.00 | 833.33 | 1666.70 |
| 11 | 2026-12-15 | 850.00 | 16.67 | 833.33 | 833.37 |
| 12 | 2027-01-15 | 841.70 | 8.33 | 833.37 | 0.00 |
| **Total** | — | **10650.00** | **650.00** | **10000.00** | **0.00** |

Comprobación: la cuota decrece porque el interés sigue al saldo insoluto; `Σ capital = 10000.00`, saldo final `0.00`.

---

## 6. MetodoAmericano — solo intereses hasta el vencimiento

Fórmula (`MetodoAmericano.vb:17-18`, `MetodoAmericano.vb:25-39`):

```text
interes_periodo = REDONDEAR(P * i) = REDONDEAR(10000 * 0.01) = 100.00
cuota_ref = 100.00
cuota_k = 100.00, capital_k = 0.00                 (k = 1..11)
cuota_12 = saldo + interes_periodo = 10000.00 + 100.00 = 10100.00
```

| # | Vencimiento | Cuota | Interés | Capital | Saldo |
| --: | :--- | ---: | ---: | ---: | ---: |
| 1 | 2026-02-15 | 100.00 | 100.00 | 0.00 | 10000.00 |
| 2 | 2026-03-15 | 100.00 | 100.00 | 0.00 | 10000.00 |
| 3 | 2026-04-15 | 100.00 | 100.00 | 0.00 | 10000.00 |
| 4 | 2026-05-15 | 100.00 | 100.00 | 0.00 | 10000.00 |
| 5 | 2026-06-15 | 100.00 | 100.00 | 0.00 | 10000.00 |
| 6 | 2026-07-15 | 100.00 | 100.00 | 0.00 | 10000.00 |
| 7 | 2026-08-15 | 100.00 | 100.00 | 0.00 | 10000.00 |
| 8 | 2026-09-15 | 100.00 | 100.00 | 0.00 | 10000.00 |
| 9 | 2026-10-15 | 100.00 | 100.00 | 0.00 | 10000.00 |
| 10 | 2026-11-15 | 100.00 | 100.00 | 0.00 | 10000.00 |
| 11 | 2026-12-15 | 100.00 | 100.00 | 0.00 | 10000.00 |
| 12 | 2027-01-15 | 10100.00 | 100.00 | 10000.00 | 0.00 |
| **Total** | — | **11200.00** | **1200.00** | **10000.00** | **0.00** |

Comprobación: el capital se amortiza íntegramente en la última cuota; saldo final `0.00`.

---

## 7. InteresSimple — interés calculado sobre el capital inicial

Fórmula (`InteresSimple.vb:17-19`, `InteresSimple.vb:25-36`):

```text
capital_fijo = REDONDEAR(10000 / 12) = 833.33
interes_periodo = REDONDEAR(10000 * 0.01) = 100.00
cuota_ref = 833.33 + 100.00 = 933.33
capital_k = 833.33 (k < 12); capital_12 = saldo
```

| # | Vencimiento | Cuota | Interés | Capital | Saldo |
| --: | :--- | ---: | ---: | ---: | ---: |
| 1 | 2026-02-15 | 933.33 | 100.00 | 833.33 | 9166.67 |
| 2 | 2026-03-15 | 933.33 | 100.00 | 833.33 | 8333.34 |
| 3 | 2026-04-15 | 933.33 | 100.00 | 833.33 | 7500.01 |
| 4 | 2026-05-15 | 933.33 | 100.00 | 833.33 | 6666.68 |
| 5 | 2026-06-15 | 933.33 | 100.00 | 833.33 | 5833.35 |
| 6 | 2026-07-15 | 933.33 | 100.00 | 833.33 | 5000.02 |
| 7 | 2026-08-15 | 933.33 | 100.00 | 833.33 | 4166.69 |
| 8 | 2026-09-15 | 933.33 | 100.00 | 833.33 | 3333.36 |
| 9 | 2026-10-15 | 933.33 | 100.00 | 833.33 | 2500.03 |
| 10 | 2026-11-15 | 933.33 | 100.00 | 833.33 | 1666.70 |
| 11 | 2026-12-15 | 933.33 | 100.00 | 833.33 | 833.37 |
| 12 | 2027-01-15 | 933.37 | 100.00 | 833.37 | 0.00 |
| **Total** | — | **11200.00** | **1200.00** | **10000.00** | **0.00** |

Comprobación: el interés no decrece (`100.00` en las 12 cuotas) porque se calcula siempre sobre `P`; saldo final `0.00`.

---

## 8. InteresCompuesto — tasa efectiva mensual

Fórmula (`InteresCompuesto.vb:17-27`, `InteresCompuesto.vb:31-47`):

```text
i_efectivo = (1 + 0.12)^(1/12) - 1
           = 0.00948879293458305
cuota_ref = P * i_efectivo / (1 - (1 + i_efectivo)^(-12))
          = 885.624... -> 885.62
interes_k = REDONDEAR(saldo_anterior * i_efectivo)
```

| # | Vencimiento | Cuota | Interés | Capital | Saldo |
| --: | :--- | ---: | ---: | ---: | ---: |
| 1 | 2026-02-15 | 885.62 | 94.89 | 790.73 | 9209.27 |
| 2 | 2026-03-15 | 885.62 | 87.38 | 798.24 | 8411.03 |
| 3 | 2026-04-15 | 885.62 | 79.81 | 805.81 | 7605.22 |
| 4 | 2026-05-15 | 885.62 | 72.16 | 813.46 | 6791.76 |
| 5 | 2026-06-15 | 885.62 | 64.45 | 821.17 | 5970.59 |
| 6 | 2026-07-15 | 885.62 | 56.65 | 828.97 | 5141.62 |
| 7 | 2026-08-15 | 885.62 | 48.79 | 836.83 | 4304.79 |
| 8 | 2026-09-15 | 885.62 | 40.85 | 844.77 | 3460.02 |
| 9 | 2026-10-15 | 885.62 | 32.83 | 852.79 | 2607.23 |
| 10 | 2026-11-15 | 885.62 | 24.74 | 860.88 | 1746.35 |
| 11 | 2026-12-15 | 885.62 | 16.57 | 869.05 | 877.30 |
| 12 | 2027-01-15 | 885.62 | 8.32 | 877.30 | 0.00 |
| **Total** | — | **10627.44** | **627.44** | **10000.00** | **0.00** |

Comprobación: `Σ capital = 10000.00`, saldo final `0.00`. El interés teórico sin redondeo por cuota es `627.448086732938 -> 627.45`; la suma de los intereses redondeados es `627.44`.

---

## 9. Comparación manual vs sistema

Valores «sistema» obtenidos con `CalculadoraTIE.Calcular` (`CalculadoraTIE.vb:21-59`) sobre las mismas cuotas generadas por cada estrategia.

| Método | TIE manual | TIE sistema | Dif. (pp) | Costo manual exacto | Costo manual redondeo por cuota | Costo sistema | Resultado |
| :--- | ---: | ---: | ---: | ---: | ---: | ---: | :--- |
| MetodoFrances | 12.6825 | 12.6826 | 0.0001 | 661.85 | 661.86 | 661.86 | PASS |
| MetodoAleman | 12.6825 | 12.6825 | 0.0000 | 650.00 | 650.00 | 650.00 | PASS |
| MetodoAmericano | 12.6825 | 12.6825 | 0.0000 | 1200.00 | 1200.00 | 1200.00 | PASS |
| InteresSimple | 23.6984 | 23.6983 | 0.0001 | 1200.00 | 1200.00 | 1200.00 | PASS |
| InteresCompuesto | 12.0000 | 11.9998 | 0.0002 | 627.45 | 627.44 | 627.44 | PASS |

Detalle de las TIE manuales:

- `MetodoFrances`, `MetodoAleman`, `MetodoAmericano`: `(1 + 0.12/12)^12 - 1 = 12.682503013197 % → 12.6825 %`.
- `InteresSimple`: TIR de la cuota exacta `933.3333333333334` durante 12 meses; anualizada da `23.6984 %`. La simulación con las cuotas redondeadas del sistema (`933.33` × 11 + `933.37`) da `23.6983 %`; si todas fueran `933.33` sería `23.6975 %`.
- `InteresCompuesto`: `(1 + i_efectivo)^12 - 1 = 12.0000 %` por construcción; el sistema reporta `11.9998 %` porque la TIR usa cuotas ya redondeadas a centavos.

Detalle de los costos manuales:

- `costo = total_pagar + comision + gastos - monto_aprobado` (`CalculadoraTIE.vb:51-57`); con comisión/gastos en cero, `costo = total_pagar - 10000.00`.
- «Manual exacto» aplica el redondeo solo al resultado final: Frances `888.487886783416 * 12 - 10000 = 661.8546 → 661.85`; compuesto `885.624... * 12 - 10000 = 627.4481 → 627.45`.
- «Manual redondeo por cuota» suma las cuotas ya redondeadas de las tablas anteriores y coincide con el sistema en los 5 casos.

Todas las diferencias están dentro de `±0.01` en montos y `±0.01` pp en TIE.

## 10. Aptitud para contrato

| Método | Apto para contrato | Observación |
| :--- | :--- | :--- |
| MetodoFrances | Sí | Registrado con `AptoContratoSiempre:=True` (`MetodoFrances.vb:9`) |
| MetodoAleman | Sí | Registrado con `AptoContratoSiempre:=True` (`MetodoAleman.vb:9`) |
| MetodoAmericano | Sí | Registrado con `AptoContratoSiempre:=True` (`MetodoAmericano.vb:9`) |
| InteresSimple | Solo hasta 26 meses | `PlazoMaximoContrato:=26` (`InteresSimple.vb:9`, `MetodoCalculoPrestamo.vb:354`) |
| InteresCompuesto | No | Ley 42/2001 prohíbe el interés sobre interés (`InteresCompuesto.vb:9`, `MetodoCalculoPrestamo.vb:355`); su TIE `11.9998 %` es demostrativa, **no contractual** |

El préstamo de evidencia de `InteresCompuesto` se inserta únicamente para validar la simulación del algoritmo; no debe presentarse como operación de crédito viable.

## 11. Reproducción

1. Crear una copia aislada de la base con `empresa_financiera.sql` y aplicar migraciones v2–v5 si la copia parte de un esquema anterior.
2. Ejecutar `Database\datos_prueba_evidencia_metodos.sql`.
3. Comparar las columnas `tasa_efectiva`, `costo_total`, `total_pagar`, `saldo_pendiente` y `saldo_capital` de `prestamos` con la tabla de comparación anterior.
4. Confirmar 60 cuotas, `Σ capital = 60000.00` global y saldo final `0.00` en cada préstamo con los `SELECT` del propio script.
