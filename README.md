# Python vs C# 개념 비교

이 문서는 Python과 C#의 주요 구조적 개념인 라이브러리, 네임스페이스, 클래스의 차이점을 설명합니다.

## 1. 개요 (Overview)

| 개념 (Concept) | Python | C# |
| :--- | :--- | :--- |
| **코드 조직 단위** | 모듈 (Module), 패키지 (Package) | 어셈블리 (Assembly), 네임스페이스 (Namespace) |
| **파일 구조** | 파일 시스템 구조가 곧 네임스페이스 | 파일 위치와 네임스페이스가 독립적 (관례상 일치시킴) |
| **진입점 (Entry Point)** | 스크립트 실행 (Top-level code) | `Main` 메서드 (반드시 클래스 내부) |
| **접근 제어** | `_` (관례적 private), `__` (name mangling) | `public`, `private`, `protected`, `internal` 등 명시적 키워드 |

---

## 2. 라이브러리 및 패키지 (Libraries & Packages)

### Python
Python에서는 **모듈(Module)**과 **패키지(Package)**가 라이브러리의 기본 단위입니다.
- **모듈**: 하나의 `.py` 파일입니다.
- **패키지**: `__init__.py` (Python 3.3+ 에서는 선택사항)를 포함하는 디렉토리입니다.
- **설치**: `pip`를 사용하여 PyPI(Python Package Index)에서 패키지를 설치합니다.

```python
# 파일 구조: my_package/utils.py
# 사용:
import my_package.utils
from my_package.utils import helper_function
```

### C#
C#에서는 **어셈블리(Assembly)**가 배포 및 버전 관리의 단위입니다. 보통 `.dll` 또는 `.exe` 파일 형태입니다.
- **프로젝트**: 소스 코드를 빌드하여 하나의 어셈블리를 생성합니다.
- **솔루션**: 여러 프로젝트를 묶어서 관리하는 컨테이너입니다.
- **설치**: `NuGet`을 사용하여 패키지를 설치합니다.

---

## 3. 네임스페이스 (Namespace)

### Python
Python은 **파일 시스템의 경로**가 곧 네임스페이스 역할을 합니다.
- 파일명이 `myscript.py`라면, `import myscript`로 가져옵니다.
- 폴더 구조가 `mypackage/submodule.py`라면, `mypackage.submodule`이 네임스페이스가 됩니다.
- 별도의 `namespace` 키워드가 없습니다.

### C#
C#은 **논리적인 네임스페이스**를 명시적으로 선언합니다. 파일 위치와 상관없이 지정할 수 있지만, 보통 폴더 구조와 일치시키는 것이 관례입니다.
- `namespace` 키워드를 사용하여 블록을 지정합니다.
- `using` 키워드로 네임스페이스를 가져옵니다.

```csharp
// 파일 위치와 상관없이 네임스페이스 지정 가능
namespace MyProject.Utilities
{
    public class Helper { ... }
}

// 사용:
using MyProject.Utilities;
```

---

## 4. 클래스 (Class)

### Python
Python은 **멀티 패러다임** 언어로, 클래스 없이 함수나 변수만으로도 코드를 작성할 수 있습니다.
- 모든 것이 객체(Object)입니다.
- `self`를 메서드의 첫 번째 인자로 명시적으로 받습니다.
- 생성자는 `__init__` 메서드입니다.

```python
# 클래스 없이 함수 정의 가능
def my_function():
    pass

class MyClass:
    def __init__(self, value):
        self.value = value
    
    def method(self):
        print(self.value)
```

### C#
C#은 **순수 객체 지향** 언어에 가까워, 모든 코드가 클래스(또는 구조체, 인터페이스 등) 내부에 있어야 합니다. (C# 9.0부터 Top-level statements가 도입되었으나, 내부적으로는 여전히 클래스로 감싸집니다.)
- `this` 키워드는 암시적으로 존재합니다.
- 생성자는 클래스 이름과 동일한 메서드입니다.

```csharp
namespace MyProject
{
    // 모든 코드는 클래스 안에 존재해야 함
    public class MyClass
    {
        private int value;

        public MyClass(int value) // 생성자
        {
            this.value = value;
        }

        public void Method()
        {
            Console.WriteLine(this.value);
        }
    }
}
```

## 요약

- **Python**은 파일과 폴더 구조가 곧 모듈과 패키지가 되며, 클래스 강제성이 없어 유연합니다.
- **C#**은 논리적인 `namespace`를 사용하며, 모든 코드가 클래스 안에 포함되는 강력한 구조를 가집니다.