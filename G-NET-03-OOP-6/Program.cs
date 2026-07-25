using System;

namespace OOPAssignment06
{
    #region PART 01: THEORETICAL QUESTIONS ANSWERS

    /*
     * Q1: Abstraction vs Encapsulation & Real-World Example
     * - Abstraction: Hiding implementation details and showing only high-level essential interface/features to the user.
     * - Encapsulation: Grouping fields and operations inside a class while hiding internally sensitive state via access modifiers (private/protected).
     * - Real-World Example (ATM Machine):
     *   • Abstraction: The touch screen and buttons ("Withdraw Cash", "Check Balance"). You interact with what it does without knowing internal routing.
     *   • Encapsulation: The safe vault holding money inside the physical frame, accessed via private security mechanisms to prevent direct tampering.
     * 
     * Q2: Abstract Class vs Interface (4 Differences & Selection Criteria)
     * - Differences:
     *   1. Multiple Inheritance: A class can implement multiple interfaces, but inherit from only one abstract class.
     *   2. State/Fields: Abstract classes support instance fields; interfaces cannot maintain instance state fields.
     *   3. Constructors: Abstract classes can have constructors; interfaces cannot.
     *   4. Access Modifiers: Abstract class members can use private, protected, or internal; interface members are public by default.
     * - Selection: Use abstract classes for tight IS-A relationships with shared code or state. Use interfaces for defining generic capabilities (CAN-DO) across unrelated class hierarchies.
     * 
     * Q3: Appliance Code Analysis
     * a) No. `Appliance` is declared as `abstract`, preventing direct instantiation.
     * b) Method analysis:
     *    • PowerConsumption(): Abstract. Forces every child appliance to supply its own wattage calculation.
     *    • Status(): Virtual. Provides a sensible default ("Standby") that derived classes may optionally override.
     *    • Label(): Concrete. Implements shared logic for all appliances using polymorphically resolved PowerConsumption().
     * c) Returns "Standby". `Toaster` inherits the default virtual implementation because it did not override `Status()`.
     * 
     * Q4: Partial Classes, Partial Methods, and Extension Methods Analysis
     * a) Partial Class: Splitting a class across multiple files. Used to separate large modules (e.g., UI, logic, or auto-generated code).
     * b) Partial Method: Signature declared in one partial class, implemented optionally in another. If `OnCalculated` implementation is deleted, the compiler removes all calls with zero runtime cost.
     * c) Extension Method: Static method extending existing types without inheritance/modification. Rules: 1. Static class, 2. Static method, 3. First parameter preceded by `this`.
     * d) Console Output:
     *    Log: result = 20
     *    $20.00
     */
    #endregion
    #region SUPPORTING CLASSES

    public class Projector
    {
        public void Start() => Console.WriteLine("Projector started.");
        public void Stop() => Console.WriteLine("Projector stopped.");
    }

    #endregion
    #region CUSTOM INTERFACES

    public interface IPrintable
    {
        void Print();
    }

    public interface IBookable
    {
        bool IsBooked { get; }
        bool Book();
        bool Cancel();
    }

    #endregion
}