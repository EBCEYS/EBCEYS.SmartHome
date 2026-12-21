# Протокол Block-Code
    
---

Описание протокола Block-Code.

Протокол вводит два понятия:

1. Блок значений
    * пример: `Name=Value;`, где:
        * Name - имя параметра
        * Value - значение параметра
        * ; - символ окончания строки
        * Имя параметра регистронезависимое
2. Блок данных
    * пример: `[Data T=D C=A];`, где
        * Data - имя блока
        * T=D - зарезервированный заголовок (TYPE)
        * C=A - пример дополнительного заголовка
        * T - ключ заголовка
        * D - значение заголовка
    * Ключ и значение заголовка регистронезависимые
    * Ключ должен быть уникальным в рамках одного блока
    * Блоки данных **НЕ** поддерживают вложенность

**Зарезервированный заголовок T:**
| Value | Description| Example |
|:---: | :---: | :---: |
| D | Device. Устройство. Использовать для передачи показаний с устройства | [dat t=d]; |
| B | Battery. Питание устройства | [dat t=b]; |
| C | Command. Данные по команде | [dat t=c]; |

Структура:
 * Сообщение должно поддерживать строгую структуру. Сначала идет блок значений корня типа, потом идут блоки данных.
 * Блоки значений между блоками данных и между блоком данных и окончанием сообщения считаются пренадлежащими блоку данных выше.
 * Тело запроса читается без учета *'\r\n'*.
 * Для разделения блоков используется ';'.

#### Типы значений в блоке значения:

 * BlockCodeNumber - float32 array:
    * split values by *','* char
    * example: *Val=123.45,123,45;*
    * "Val=n" - no value (null)
    * "Val=1234,n,12314" - нет данных со второго датчика
 * BlockCodeString - string:
    * covers by *"*
    * example: *Dsc="some string";*
    * *Dsc=n* - no value (null)
    * '"' and ';' и прочие экранируются через '\\'.
 * BlockCodeBoolean - bool array:
    * split values by *','* char
    * example: *Bol=t,f,n,f;* => `bool Flag = [true, false, null, false];`
    * "Bol=n" - no value (null)
 * BlockCodeBit - bits:
    * one value (int32)
    * example: *Bit=5;* => `101`
    * "Bit=n" - no value (null)

### Разбор сообщения на примере:

Тело в формате Json 381B (gziped(level - 6): 194B)
```json
{
  "Number": "3214",
  "NumberNamed": "31241",
  "Bit": "1",
  "NumberNullable": "3214",
  "NumberNullableNamed": "3212131",
  "String": "some",
  "Boolean": "t,f,t,f",
  "TestData": {
    "Number": "n",
    "AdditionalHeaders": {}
  },
  "TestDataNullable": {
    "Number": "1",
    "DataType": 1,
    "AdditionalHeaders": {}
  },
  "TestDataNamed": {
    "Number": "12341.123,1239104.1",
    "NumberNullable": "1",
    "DataType": 1,
    "AdditionalHeaders": {
      "a": "b",
      "c": "d"
    }
  }
}
```

Тело в формате Block-Code 205B (gziped(level - 6): 157B)
```ini
Number=3214;
Some=31241;
Bit=1;
NumberNullable=3214;
SNnv=3212131;
String="some";
Boolean=t,f,t,f;
[TestData];
Number=n;
[TestDataNullable T=D];
Number=1;
[TD T=D a=b c=d];
Number=12341.123,1239104.1;
NumberNullable=1;
```

Разберем указанный пример.
 * Блок значений (все до блока данных `[TestData]`)
    * Number,Some и т.д. пренадлежат корневому объекту (`{...}` в JSON).
 * Блок данных (`[TestData]` и все что после)
    * `Number` между `[TestData]` и `[TestDataNullable...` пренадлежит блоку `[TestData]`
 * Значение `Number=n;` означает, что первый элемент массива *Number* - *null*, а не что само поле *Number* = *null*.

А теперь сам объект описаный на языке *c#*:
```cs
    private static TestDto CreateTestDto()
    {
        var src = new TestDto
        {
            TestDataNamed = new TestDataDto
            {
                DataType = EBlockCodeDataType.D,
                AdditionalHeaders = new DataBlockHeaders(('a', 'b'), ('c', 'd')),
                Number = new BlockCodeNumber([12341.12314f, 1239104.1231f]),
                NumberNullable = 1,
                NumberNullableNull = null
            },
            Bit = 1,
            Number = 3214,
            NumberNullable = 3214,
            NumberNullableNull = null,
            Boolean = new BlockCodeBoolean([true, false, true, false]),
            NumberNamed = 31241,
            NumberNullableNamed = 3212131,
            NumberNullableNullNamed = null,
            String = "some",
            TestData = new TestDataDto(),
            TestDataNullable = new TestDataDto
            {
                Number = 1,
                DataType = EBlockCodeDataType.D
            },
            TestDataNullableNull = null
        };
        return src;
    }

    public record TestDto
    {
        public BlockCodeNumber Number { get; set; }

        [BlockCodePropertyName("Some")] public BlockCodeNumber NumberNamed { get; set; }

        public BlockCodeBit Bit { get; set; }

        public BlockCodeNumber? NumberNullable { get; set; }
        public BlockCodeNumber? NumberNullableNull { get; set; }

        [BlockCodePropertyName("SNn")] public BlockCodeNumber? NumberNullableNullNamed { get; set; }

        [BlockCodePropertyName("SNnv")] public BlockCodeNumber? NumberNullableNamed { get; set; }

        public BlockCodeString String { get; set; }

        public BlockCodeBoolean Boolean { get; set; }

        public TestDataDto TestData { get; set; } = null!;
        public TestDataDto? TestDataNullable { get; set; }
        public TestDataDto? TestDataNullableNull { get; set; }

        [BlockCodePropertyName("TD")] public required TestDataDto TestDataNamed { get; set; }
    }

    public record TestDataDto : BlockCodeDataBlockBase
    {
        public BlockCodeNumber Number { get; set; }
        public BlockCodeNumber? NumberNullable { get; set; }
        public BlockCodeNumber? NumberNullableNull { get; set; }
    }
```

***Прим. рамеры в байтах до и после компресси указаны без учета переноса строк и лишних пробелов. Оригинальные сообщения:***

*Json:*
```json
{"Number":"3214","NumberNamed":"31241","Bit":"1","NumberNullable":"3214","NumberNullableNamed":"3212131","String":"some","Boolean":"t,f,t,f","TestData":{"Number":"n","AdditionalHeaders":{}},"TestDataNullable":{"Number":"1","DataType":1,"AdditionalHeaders":{}},"TestDataNamed":{"Number":"12341.123,1239104.1","NumberNullable":"1","DataType":1,"AdditionalHeaders":{"a":"b","c":"d"}}}
```
Настройки сериализации JSON:
```cs
var jsonSettings = new JsonSerializerOptions
    {
        WriteIndented = false,
        IncludeFields = false,
        IgnoreReadOnlyFields = true,
        IgnoreReadOnlyProperties = false,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        Converters =
        {
            new BlockCodePropsConverter<BlockCodeBit>(),
            new BlockCodePropsConverter<BlockCodeBoolean>(),
            new BlockCodePropsConverter<BlockCodeNumber>(),
            new BlockCodePropsConverter<BlockCodeString>()
        }
    };
```
*Block-Code:*
```
Number=3214;Some=31241;Bit=1;NumberNullable=3214;SNnv=3212131;String="some";Boolean=t,f,t,f;[TestData];Number=n;[TestDataNullable T=D];Number=1;[TD T=D a=b c=d];Number=12341.123,1239104.1;NumberNullable=1;
```