# Payway SDK .NET

![banner](./docs/img/payway-banner.png)

Módulo de conexión con el gateway de pago **Payway**.

> [!IMPORTANT]
> ### 📘 La documentación completa está en el portal de Payway
> Este README es solo una introducción. Ahí vas a encontrar guías de integración, ejemplos y la referencia completa de la API.
>
> ### 👉 [Ir a la documentación del SDK .NET](https://documentacion-ventasonline.payway.com.ar/docs/sdk-s/wcbxzncsdl0va-alcance)

> [!WARNING]
> Desde la versión **2.0**, el campo `amount` es de tipo `Long` y sus **2 últimos dígitos son los decimales**. Por ejemplo, $1250,45 se envía como `125045`.

---

## ⚙️ Cómo funciona

El **SDK .NET** se integra en el backend del comercio y cubre todo el ciclo de pago:

- Generación de tokens de pago
- Procesamiento de pagos en todas las verticales disponibles
- Creación y consulta de links de pago
- Devoluciones y anulaciones
- Consulta del historial de transacciones

> También hay SDKs de backend para **Java**, **PHP** y **Node.js**, con las mismas funcionalidades.

### 🧩 Opcional: SDK JavaScript

Si el comercio quiere capturar los datos de la tarjeta desde su frontend, puede sumar la **SDK JavaScript**. Esta SDK muestra un formulario de pago, toma los datos de la tarjeta y genera el token. Después, el backend usa ese token para procesar el pago con el SDK .NET.

| Modalidad | Generación del token | Procesamiento del pago |
|---|---|---|
| **Solo backend** | SDK .NET | SDK .NET |
| **Con formulario en el frontend** *(opcional)* | SDK JavaScript | SDK .NET |

---

## 🛟 Soporte

| Horario | Alcance |
|---|---|
| Lunes a viernes, de 9 a 18 h | Soporte técnico, atención comercial y soporte transaccional |
| Fuera de horario | Control de red |

- 📞 **Teléfono:** +54 11 4379 3460
- ✉️ **Implementaciones:** integraciones-ventasonline@payway.com.ar
- 🚨 **Control de red** (si hay una disrupción transaccional): controldered@payway.com.ar

---

<p align="center">
  <a href="https://documentacion-ventasonline.payway.com.ar/docs/sdk-s/wcbxzncsdl0va-alcance">
    <img src="https://img.shields.io/badge/Documentaci%C3%B3n%20SDK%20.NET-Ir%20al%20portal%20%E2%86%92-00A3E0?style=for-the-badge" alt="Documentación SDK .NET">
  </a>
</p>
