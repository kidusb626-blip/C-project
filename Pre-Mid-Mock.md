# Part 1: Software Development, Methodologies & Principles

## 1. Choosing the Right SDLC Model

There is no single software development model that is suitable for every
project. The choice depends on the project's requirements, risks, size,
and expected changes.

-   **Project A -- Flight Control System:** This is a high-risk,
    mission-critical system where failure could cause loss of life.
    Requirements need to be carefully defined, documented, and tested.
    The **Waterfall model** may be suitable because it follows a
    structured sequence of development stages. The **Spiral model** may
    also be suitable because it includes repeated risk analysis.
-   **Project B -- Food Delivery Startup:** This project operates in a
    changing market, where customer needs and requirements may change
    frequently. **Agile/Scrum** is suitable because it supports
    iterative development, frequent feedback, and regular releases.
    **RAD (Rapid Application Development)** may also help produce a
    prototype quickly and gather user feedback.

## 2. The Hidden Trade-offs of RAD

**RAD** focuses on developing and delivering working software quickly.
However, prioritizing speed can lead to weak architecture and technical
debt.

Developers may take shortcuts in database design, code organization, or
planning to produce a prototype quickly. These shortcuts may become
problems as the application grows. The system may become difficult to
maintain, scale, or support under heavy workloads.

RAD may also involve less detailed upfront risk analysis, making it less
suitable for systems that require very high reliability.

## 3. Balancing Software Development Principles

Software development principles should be balanced. Applying one
principle too strictly can conflict with other principles.

-   **DRY (Don't Repeat Yourself):** Avoids unnecessary duplication of
    code.
-   **KISS (Keep It Simple):** Encourages simple solutions that are easy
    to understand and maintain.
-   **YAGNI (You Aren't Gonna Need It):** Advises developers not to
    build features or complexity before they are actually needed.
-   **Separation of Concerns:** Organizes software so that different
    parts have distinct responsibilities.

For example, trying too hard to eliminate every repeated line of code
can lead to complicated abstractions, which violates KISS. Creating too
many classes and interfaces for a small feature can also make a project
unnecessarily complex and violate YAGNI. This is called
**over-engineering**.

## 4. The Economics of Testing

Finding and fixing a defect early is usually less expensive than fixing
it after the software has been released.

If a requirements error is found during the design stage, the
documentation can be corrected. If it is found after deployment,
developers may need to change the code, test the fix, redeploy the
application, and deal with possible effects on users or data.

-   **TDD (Test-Driven Development):** Developers write tests before
    writing the code. The tests help define the expected behavior and
    identify defects early.
-   **Code Reviews:** Other developers examine code before it is merged
    into the main codebase. This can reveal logical errors and other
    problems before they affect more parts of the system.

Early testing and code reviews help prevent defects from spreading and
becoming more expensive to fix.

# Part 2: .NET Architecture, C#, and Windows Programming

## 5. MSIL, JIT, and the Platform Independence Paradox

**MSIL (Microsoft Intermediate Language)** is the intermediate code
produced when a .NET program is compiled. It is not directly tied to a
particular processor.

The **JIT (Just-In-Time) compiler** converts MSIL into native machine
code when the program runs. This allows the same intermediate code to be
compiled for different processor architectures.

However, traditional **.NET Framework** applications depend on the
Windows-specific **CLR (Common Language Runtime)** and may use Windows
APIs such as Win32. Therefore, they are generally platform-dependent.

**Mono** is an open-source implementation of .NET that made it possible
to run supported C# and .NET applications on platforms such as Linux and
macOS.

## 6. Managed vs. Unmanaged Code and Language Interoperability

### Managed Code

Managed code runs under the control of the CLR. The CLR provides
services such as:

-   Automatic memory management through Garbage Collection.
-   Type-safety checks.
-   Array-bound checks.
-   Runtime support and exception handling.

These services help make applications safer and more reliable.

### Unmanaged Code

Unmanaged code runs outside the CLR's management. The programmer has
more direct control over memory and system resources, but must manage
these carefully. Mistakes can cause memory-related errors, crashes, or
security problems.

### CTS (Common Type System)

The **Common Type System (CTS)** defines how data types are declared,
used, and managed in .NET. It allows different .NET languages to work
with compatible types.

For example, the C# type `int` and the VB.NET type `Integer` represent
the same underlying .NET type. This makes it possible for code written
in different .NET languages to interact.

## 7. Solving DLL Hell

**DLL Hell** refers to problems that occur when applications depend on
different versions of the same shared library. Installing or updating
one version may overwrite another version and cause an application to
stop working.

.NET helps address these problems through:

-   **Assemblies:** The basic deployment and versioning units in .NET.
    An assembly is usually a `.dll` or `.exe` file.
-   **Manifest:** Assembly information that describes the assembly and
    its dependencies, including version information.
-   **Strong Names:** Cryptographic identities used to identify
    assemblies.
-   **Global Assembly Cache (GAC):** A machine-wide store that can hold
    multiple versions of shared assemblies side by side.

### Namespace vs. Assembly

A **namespace** is a logical way to organize related types, such as
`System.IO`.

An **assembly** is a physical compiled file, usually a `.dll` or `.exe`.
One assembly can contain multiple namespaces.

## 8. Abstraction in Data Access: ADO.NET vs. Entity Framework

### ADO.NET

ADO.NET provides direct access to databases using objects such as
Connections, Commands, DataReaders, and DataSets.

Developers often write SQL statements, open and close database
connections, execute commands, and map database results to C# objects or
variables. This gives developers detailed control, but it also requires
more manual work.

### Entity Framework

**Entity Framework (EF)** is an Object-Relational Mapper (ORM). It
allows developers to work with C# objects while EF handles much of the
communication between those objects and the database. It can generate
SQL and manage object-to-database mapping.

### Comparison

-   **ADO.NET:** Provides more direct control over SQL and database
    operations, but requires more manual coding.
-   **Entity Framework:** Reduces repetitive data-access code and makes
    it easier to work with objects, but generated SQL may not always be
    as efficient as carefully written SQL.

## 9. Under the Hood of Event-Driven Programming

A console application usually starts at `Main()`, executes its
instructions, and then exits.

A Windows Forms application works differently. It starts an
**event/message loop** that waits for messages from the operating
system. These messages can represent actions such as clicking a button
or moving a window.

When a user clicks a button:

1.  The operating system sends a message to the application.
2.  The application's message loop receives the message.
3.  The relevant event is raised.
4.  The registered **event handler** runs the code associated with that
    event.

In C#, **delegates** are used to reference methods that can handle
events. Lambda expressions can also be used to write event-handling
code.

## 10. Designing Desktop Interfaces: SDI vs. MDI vs. Explorer

The interface design should match the way users work with the
application.

### SDI (Single Document Interface)

SDI is suitable for applications that work with one document or task at
a time. Each document or application instance opens in a separate
window.

**Example:** A simple unit converter.

### MDI (Multiple Document Interface)

MDI allows multiple child windows to be displayed inside one parent
window. It is useful when users need to work with or compare several
documents in one application workspace.

**Example:** An application for managing multiple financial
spreadsheets.

When the parent window closes, its child windows close as well.

### Explorer Interface

An Explorer-style interface is useful for displaying hierarchical
information. It commonly uses a split layout:

-   A **TreeView** on the left displays a hierarchy.
-   A **ListView** on the right displays the items related to the
    selected node.

**Example:** An employee directory.

### Container Controls

Windows Forms provides container controls for grouping and arranging
interface elements:

-   **Panel:** Groups controls together.
-   **GroupBox:** Groups related controls under a caption.
-   **SplitContainer:** Divides an area into two resizable sections.
