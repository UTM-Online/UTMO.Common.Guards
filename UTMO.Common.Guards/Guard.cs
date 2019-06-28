// ***********************************************************************
// Assembly         : UTMO.Common.Guards
// Author           : joirwi
// Created          : 06-28-2019
// ***********************************************************************
// <copyright file="Guard.cs" company="UTMO.Common.Guards">
//     Copyright (c) . All rights reserved.
// </copyright>
// ***********************************************************************

namespace UTMO.Common.Guards
{
    using System;
    using System.Diagnostics.CodeAnalysis;

    /// <summary>
    ///     Static Class containing the guard clause logic
    /// </summary>
    [SuppressMessage("ReSharper", "ExceptionNotDocumented", Justification = "Exceptions are user generated.  Suppression Approved!")]
    public static class Guard
    {
        /// <summary>
        ///     Validates that the <paramref name="requirement" /> is true and throws and exception if not.
        /// </summary>
        /// <typeparam name="T">The exception that the caller wants thrown if <paramref name="requirement" /> is evaluated as false</typeparam>
        /// <param name="requirement">The expression being evaluated by the guard.</param>
        public static void Requires<T>(bool requirement)
            where T : Exception, new()
        {
            if (!requirement)
            {
                throw new T();
            }
        }

        /// <summary>
        ///     If the supplied <paramref name="requirement"/> is evaluated as false throws an exception of type <typeparamref name="T"/> with the message supplied in <paramref name="exceptionMessage"/>.
        /// </summary>
        /// <typeparam name="T">The type of exception to throw</typeparam>
        /// <param name="requirement">The user supplied expression to be evaluated.</param>
        /// <param name="exceptionMessage">The exception message to include if the requirement is not met.</param>
        public static void Requires<T>(bool requirement, string exceptionMessage)
            where T : Exception, new()
        {
            if (!requirement)
            {
                var exception = new Exception(exceptionMessage);
                throw (T)exception;
            }
        }

        /// <summary>
        ///     If the supplied <paramref name="requirement"/> is evaluated as false then the <paramref name="exceptionFactory"/> is used to generate and throw the specified exception.
        /// </summary>
        /// <typeparam name="T">The type of exception to be thrown</typeparam>
        /// <param name="requirement">The expression to be evaluated.</param>
        /// <param name="exceptionFactory">The exception factory.</param>
        public static void Requires<T>(bool requirement, Func<T> exceptionFactory)
            where T : Exception
        {
            if (exceptionFactory == null)
            {
                throw new ArgumentNullException(nameof(exceptionFactory));
            }

            if (!requirement)
            {
                var exception = exceptionFactory.Invoke();
                throw exception;
            }
        }

        /// <summary>
        ///     Tests a string for a null or white space value and throws a <see cref="ArgumentNullException"/> if true.
        /// </summary>
        /// <param name="name">The name of the property, field, or argument being evaluated.</param>
        /// <param name="value">The value of the property, field, or argument being evaluated.</param>
        /// <exception cref="ArgumentNullException">Thrown if <paramref name="value"/> is evaluated to only contain a null value or a white space.</exception>
        public static void StringNotNull(string name, string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentNullException(name);
            }
        }
    }
}