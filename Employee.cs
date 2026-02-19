using System;

namespace OperatorsAssignment
{
    // Represents an employee with an Id and name information.
    public class Employee
    {
        // Unique identifier for the employee.
        public int Id { get; set; }

        // Employee's first name.
        public string FirstName { get; set; } = string.Empty;

        // Employee's last name.
        public string LastName { get; set; } = string.Empty;

        // Overload the == operator so that two Employee objects are considered equal
        // when their Id values match.
        public static bool operator ==(Employee? left, Employee? right)
        {
            // If both references point to the same object (or both are null), they are equal.
            if (ReferenceEquals(left, right))
                return true;

            // If one is null and the other is not, they cannot be equal.
            if (left is null || right is null)
                return false;

            // Compare by Id as required by the assignment.
            return left.Id == right.Id;
        }

        // Overload the != operator (comparison operators must be overloaded in pairs).
        public static bool operator !=(Employee? left, Employee? right)
        {
            // != is simply the inverse of ==.
            return !(left == right);
        }

        // Override Equals so the class behaves consistently with the overloaded operators.
        public override bool Equals(object? obj)
        {
            // If the object isn't an Employee, it cannot be equal.
            if (obj is not Employee other)
                return false;

            // Use the same comparison rule as operator== (Id comparison).
            return Id == other.Id;
        }

        // Override GetHashCode so that equal objects have the same hash code.
        public override int GetHashCode()
        {
            // Hash code is based on Id because equality is based on Id.
            return Id.GetHashCode();
        }
    }
}
