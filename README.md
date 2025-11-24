# 🐾 MoodPaw - Emociones Caninas

**Aplicación móvil para el monitoreo y análisis de estados emocionales en perritos.**

## 📱 Descripción

**EmocionesCaninasMoodPaw** es una aplicación desarrollada en **.NET MAUI** que permite a los dueños de mascotas registrar, monitorear y analizar los estados emocionales de sus perros. La aplicación utiliza **SQLite** como base de datos local para almacenar toda la información de manera persistente.

## ✨ Características Principales

- 🔐 **Sistema de autenticación** con login seguro
- 🐕 **Gestión de perros**: Registra información detallada de tus mascotas
- 😊 **Registro de emociones**: Documenta estados emocionales con intensidad y observaciones
- 📊 **Análisis estadístico**: Visualiza patrones de comportamiento y estados predominantes
- 💡 **Recomendaciones automáticas**: Recibe sugerencias personalizadas basadas en el análisis emocional
- 💾 **Almacenamiento local**: Todos los datos se guardan en SQLite sin necesidad de conexión a internet

## 🏗️ Arquitectura y Tecnologías

### **Stack Tecnológico**
- **Framework**: .NET MAUI (Multi-platform App UI)
- **Lenguajes**: C# y XAML
- **Base de datos**: SQLite con sqlite-net-pcl
- **Patrón de diseño**: Code-behind (sin MVVM ni capas adicionales)
- **Navegación**: NavigationPage

### **Estructura del Proyecto**
```
EmocionesCaninasMoodPaw/
│
├── Models/                      # Modelos de datos (Entidades SQLite)
│   ├── Usuario.cs              # Modelo de usuario
│   ├── Perro.cs                # Modelo de mascota
│   ├── Emocion.cs              # Modelo de registro emocional
│   └── Recomendacion.cs        # Modelo de recomendaciones
│
├── App.xaml / App.xaml.cs      # Configuración inicial y base de datos
├── LoginPage.xaml/.cs          # Pantalla de inicio de sesión
├── MainPage.xaml/.cs           # Menú principal
├── PerrosPage.xaml/.cs         # Gestión de perros
├── EmocionesPage.xaml/.cs      # Registro de emociones
├── AnalisisPage.xaml/.cs       # Análisis estadístico
└── RecomendacionesPage.xaml/.cs # Recomendaciones
```

## 📐 Layouts Utilizados

La aplicación implementa diversos layouts de XAML para crear interfaces responsivas y atractivas:

### **1. VerticalStackLayout**
- **Uso**: Organización vertical de elementos
- **Ubicación**: Todas las páginas para estructurar formularios y contenido
- **Ejemplo**: LoginPage, formularios de entrada de datos

```xml
<VerticalStackLayout Padding="30" Spacing="20">
    <Label Text="Título" />
    <Entry Placeholder="Campo" />
    <Button Text="Acción" />
</VerticalStackLayout>
```

### **2. Grid**
- **Uso**: Diseño en cuadrícula para organizar elementos en filas y columnas
- **Ubicación**: MainPage (menú de módulos), páginas con formularios y listas
- **Ejemplo**: Menú principal con 2x2 grid de botones

```xml
<Grid RowDefinitions="Auto,Auto" 
      ColumnDefinitions="*,*" 
      RowSpacing="15" 
      ColumnSpacing="15">
    <Button Grid.Row="0" Grid.Column="0" Text="Módulo 1" />
    <Button Grid.Row="0" Grid.Column="1" Text="Módulo 2" />
</Grid>
```

### **3. ScrollView**
- **Uso**: Permite desplazamiento vertical del contenido
- **Ubicación**: LoginPage, AnalisisPage, RecomendacionesPage
- **Beneficio**: Adapta el contenido a diferentes tamaños de pantalla

```xml
<ScrollView>
    <VerticalStackLayout>
        <!-- Contenido extenso -->
    </VerticalStackLayout>
</ScrollView>
```

### **4. Frame**
- **Uso**: Contenedores con bordes redondeados y sombras
- **Ubicación**: Todas las páginas para agrupar contenido relacionado
- **Propiedades**: CornerRadius, Padding, HasShadow, BackgroundColor

```xml
<Frame CornerRadius="15" Padding="20" HasShadow="True">
    <VerticalStackLayout>
        <!-- Contenido agrupado -->
    </VerticalStackLayout>
</Frame>
```

### **5. CollectionView**
- **Uso**: Mostrar listas de elementos con binding de datos
- **Ubicación**: PerrosPage, EmocionesPage, AnalisisPage, RecomendacionesPage
- **Ventaja**: Virtualización y rendimiento optimizado

```xml
<CollectionView x:Name="collectionPerros">
    <CollectionView.ItemTemplate>
        <DataTemplate>
            <Frame>
                <!-- Template de cada item -->
            </Frame>
        </DataTemplate>
    </CollectionView.ItemTemplate>
</CollectionView>
```

## 🗄️ Base de Datos SQLite

### **Tablas Implementadas**

#### **1. Usuarios**
```csharp
- Id (PrimaryKey, AutoIncrement)
- NombreUsuario (Unique)
- Contraseña
- NombreCompleto
```

#### **2. Perros**
```csharp
- Id (PrimaryKey, AutoIncrement)
- Nombre
- Raza
- Edad
- Descripcion
- UsuarioId (Foreign Key)
```

#### **3. Emociones**
```csharp
- Id (PrimaryKey, AutoIncrement)
- PerroId (Foreign Key)
- EstadoEmocional
- Intensidad (1-10)
- Observaciones
- Fecha
```

#### **4. Recomendaciones**
```csharp
- Id (PrimaryKey, AutoIncrement)
- PerroId (Foreign Key)
- TipoRecomendacion
- Titulo
- Descripcion
- FechaCreacion
- Aplicada (Boolean)
```

## 🔑 Credenciales de Prueba

La aplicación incluye un usuario de prueba precargado:

- **Usuario**: `admin`
- **Contraseña**: `1234`

## 📱 Módulos de la Aplicación

### **1. Login**
- Autenticación contra base de datos SQLite
- Validación de credenciales
- Navegación automática al menú principal

### **2. Mis Perros**
- **CRUD completo** de mascotas
- Campos: Nombre, Raza, Edad, Descripción
- Lista visual con opción de eliminación

### **3. Registro de Emociones**
- Selección de perro registrado
- 8 estados emocionales predefinidos:
  - 😊 Feliz
  - 😢 Triste
  - 😰 Ansioso
  - 😌 Calmado
  - 😫 Estresado
  - 😴 Somnoliento
  - 🤗 Juguetón
  - 😠 Agresivo
- Slider de intensidad (1-10)
- Campo de observaciones
- Registro con timestamp automático

### **4. Análisis Emocional**
- Estadísticas generales (total de registros, promedio de intensidad, período)
- Estado emocional predominante con porcentaje
- Distribución completa de emociones
- Tendencias de los últimos 7 días
- Recomendaciones automáticas basadas en análisis

### **5. Recomendaciones**
- Generación automática de sugerencias basadas en patrones emocionales
- Agregar recomendaciones manuales
- Clasificación por tipo: Actividad, Alimentación, Entrenamiento, Cuidado, Salud
- Marcar recomendaciones como aplicadas
- Eliminar recomendaciones

## 📊 Funcionalidades Técnicas

### **Operaciones CRUD**
Todas las operaciones se realizan directamente en los archivos `.xaml.cs`:

```csharp
// Crear
App.Database.Insert(nuevaEntidad);

// Leer
var lista = App.Database.Table<Entidad>().ToList();

// Actualizar
App.Database.Update(entidad);

// Eliminar
App.Database.Delete<Entidad>(id);
```

### **Navegación**
```csharp
// Navegar a nueva página
await Navigation.PushAsync(new PaginaDestino());

// Regresar
await Navigation.PopAsync();

// Volver al inicio
await Navigation.PopToRootAsync();
```

### **Data Binding**
```xml
<Label Text="{Binding Propiedad}" />
<Label Text="{Binding Fecha, StringFormat='{0:dd/MM/yyyy}'}" />
```

## 🔮 Características Destacadas

1. **Análisis Inteligente Simulado**: La aplicación simula un análisis de IA para generar recomendaciones personalizadas basadas en:
   - Estado emocional predominante
   - Intensidad promedio de emociones
   - Patrones temporales

2. **Arquitectura Simple**: Sin capas adicionales ni MVVM, toda la lógica está en los archivos code-behind para facilitar el mantenimiento y comprensión.

3. **Base de Datos Persistente**: SQLite garantiza que todos los datos se mantengan entre sesiones de la aplicación.

4. **Interfaz Intuitiva**: Diseño limpio con navegación clara y feedback visual constante.

## 📝 Notas de Desarrollo

- **Sin uso de APIs externas**: Toda la funcionalidad es local
- **Sin almacenamiento en la nube**: Datos guardados únicamente en el dispositivo
- **Sin patrones complejos**: Implementación directa para facilitar el aprendizaje
- **Compatible con múltiples plataformas**: Android, iOS, Windows, macOS

## 👨‍💻 Autoras

Desarrollado con 🐾 para el curso de Programación 4.
- Martina Damián
- Nicole Yépez
- Sara Chiriboga
