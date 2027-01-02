# Протокол обмена между сервером и устройством:

### Headers:

---

|      Key      |      Value      |       Description        | Required |
|:-------------:|:---------------:|:------------------------:|:--------:|
| Authorization | prefix-{GUID:N} |          ApiKey          |   true   |
|    Device     |     number      | The device's type number |   true   |

## Method: Send data

### Request:

Example:

```
POST /dat HTTP/1.1
Host: some-server.ru
Authorization: prefix-550e8400e29b41d4a716446655440000
Device: 23141421
Content-Type: text/plain; charset=us-ascii
Content-Length: ****

[Dat];
Val=1234.41231,1234.41231,1234.41231,41231;
[Bat];
Val=321.32142141,321.32142141;
[Met];
Dsc="some additional description";
```

* Dat - data, данные. Блок для передачи показаний. T - type, тип прибора (TODO: таблицу с типами).
    * D - device, устройство. Блок для передачи показаний прибора. Обязательный.
        * Val - value, значение. Показания датчиков.
    * B - battery, питание. Блок для передачи показателей питания прибора.
        * Val - value, значение. Показания батареи.
* Met - meta, метаданные. Блок для передачи метаданных. Опциональный.
    * Dsc - description, описание. Текстовое описание состояния устройства.

### Response:

```
HTTP/1.1 200 OK
Date: Wed, 16 Dec 2026 11:20:00 GMT
Content-Type: text/plain; charset=us-ascii
Content-Length: ***

[Com];
Val=1;
[Met];
Dsc="some";
```

Блоки:

* Com - Command. Команда. Данные о команде у сервера для устройства. Опициональный блок
* Met - meta, метаданные.

| Block | Property |  Type   |                              Description                              | Required |
|:-----:|:--------:|:-------:|:---------------------------------------------------------------------:|:--------:|
|  Com  |   Val    | boolean | 1 - устройтсво должно забрать команду. 0 - нет команд для устройства. |  false   |
|  Met  |   Dsc    | string  |                      Доп описание для сообщения                       |  false   |

Прим. Если блок или значение Com.Val не передано или `n`, считать будто команд для устройства нет.

## Method: Get command

### Request:

```
GET /com HTTP/1.1
Host: some-server.ru
Authorization: prefix-550e8400e29b41d4a716446655440000
Device: 23141421
```

### Response:

```
HTTP/1.1 200 OK
Date: Wed, 16 Dec 2026 11:20:00 GMT
Content-Type: text/plain; charset=us-ascii
Content-Length: ***

[Com];
Cod=1;
[Opt];
[Met];
Dsc="some";
```

Блоки:

* Com - Command. Команда. Данные о команде у сервера для устройства. Опициональный блок
* Opt - Options. Опции. Параметры для устройства.
* Met - meta, метаданные.

| Block | Property |  Type  |                                       Description                                       | Required |
|:-----:|:--------:|:------:|:---------------------------------------------------------------------------------------:|:--------:|
|  Com  |   Cod    |  bits  | Последовательность бит кода команды. (TODO: таблицу с командами для каждого устройства) |   true   |
|  Opt  |          |        |                             Блок будет доработан в будущем                              |  false   |
|  Met  |   Dsc    | string |                               Доп описание для сообщения                                |  false   |

## Metod: Command executed

### Request:

```
POST /com HTTP/1.1
Host: some-server.ru
Authorization: prefix-550e8400e29b41d4a716446655440000
Device: 23141421

[Com];
Cod=123;
Res=1;
Err=0;
[Dat T=C];
[Met];
Dsc="some";
```

Блоки:

* Com - Command. Команда. Данные о статусе выполнения команды.
* Dat T=C - Data Type=Command. Данные команды. Данные о результате или процессе выполнения команды.
* Met - meta, метаданные.

|  Block  | Property |  Type   |                                            Description                                             | Required |
|:-------:|:--------:|:-------:|:--------------------------------------------------------------------------------------------------:|:--------:|
|   Com   |   Cod    |  bits   |  Последовательность бит кода принятой команды. (TODO: таблицу с командами для каждого устройства)  |   true   |
|   Com   |   Res    | boolean | 1 - команда выполнена успешно или с ошибкой. 0 - команда в процессе выполнения, передается статус. |   true   |
|   Com   |   Err    |  bits   |                             0/n - ошибок нет. Остальное - код ошибки.                              |  false   |
| Dat T=C |          |         |                      данный блок заполняется индивидуально для каждой команды                      |  false   |
|   Met   |   Dsc    | string  |                                     Доп описание для сообщения                                     |  false   |

### Response:

```
HTTP/1.1 200 OK
Date: Wed, 16 Dec 2026 11:20:00 GMT
Content-Type: text/plain; charset=us-ascii
Content-Length: ***

[Com]
Cod=123;
Stp=1;
Res=123;
```

Блоки:

* Com - Command. Команда. Данные по команде.

| Block | Property |  Type   |                                           Description                                            | Required |
|:-----:|:--------:|:-------:|:------------------------------------------------------------------------------------------------:|:--------:|
|  Com  |   Cod    |  bits   | Последовательность бит кода принятой команды. (TODO: таблицу с командами для каждого устройства) |   true   |
|  Com  |   Stp    | boolean |        1 - необходимо остановить выполнение команды. 0/n - продолжать выполнять команду.         |   true   |
|  Com  |   Res    |  bits   |           биты причины остановки команды (TODO: таблицу с причинами придумать позже).            |  false   |