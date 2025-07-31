using SalamTech.BLL.FilterBuilder.Generic;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;

namespace SalamTech.BLL.FilterBuilder
{
    /// <summary>   A builder. </summary>
    public static class Builder
    {
        /// <summary>   The contains method. </summary>
         private static MethodInfo containsMethod = typeof (string).GetMethod("Contains", new Type[]{typeof (string)});
       // private static MethodInfo containsMethod = typeof(string).GetMethod("Contains", new Type[0]);

        /// <summary>   The trim method. </summary>
        private static MethodInfo trimMethod = typeof(string).GetMethod("Trim", new Type[0]);

        /// <summary>   to lower method. </summary>
        private static MethodInfo toLowerMethod = typeof(string).GetMethod("ToLower", new Type[0]);

        /// <summary>   The starts with method. </summary>
        private static MethodInfo startsWithMethod = typeof(string).GetMethod("StartsWith", new[] { typeof(string) });

        /// <summary>   The ends with method. </summary>
        private static MethodInfo endsWithMethod = typeof(string).GetMethod("EndsWith", new[] { typeof(string) });

        /// <summary>   The expressions. </summary>
        private static readonly Dictionary<Operation, Func<Expression, Expression, Expression>> Expressions;

        /// <summary>   Static constructor. </summary>
        static Builder()
        {
            Expressions = new Dictionary<Operation, Func<Expression, Expression, Expression>>();
            Expressions.Add(Operation.Equals, (member, constant) => Expression.Equal(member, constant));
            Expressions.Add(Operation.NotEquals, (member, constant) => Expression.NotEqual(member, constant));
            Expressions.Add(Operation.GreaterThan, (member, constant) => Expression.GreaterThan(member, constant));
            Expressions.Add(Operation.GreaterThanOrEquals, (member, constant) => Expression.GreaterThanOrEqual(member, constant));
            Expressions.Add(Operation.LessThan, (member, constant) => Expression.LessThan(member, constant));
            Expressions.Add(Operation.LessThanOrEquals, (member, constant) => Expression.LessThanOrEqual(member, constant));
            Expressions.Add(Operation.Contains, (member, constant) => Contains(member, constant));
            Expressions.Add(Operation.StartsWith, (member, constant) => Expression.Call(member, startsWithMethod, constant));
            Expressions.Add(Operation.EndsWith, (member, constant) => Expression.Call(member, endsWithMethod, constant));
        }

        ///-------------------------------------------------------------------------------------------------
        /// <summary>   Gets an expression. </summary>
        ///
        /// <typeparam name="T">    Generic type parameter. </typeparam>
        /// <param name="filter">   Specifies the filter. </param>
        ///
        /// <returns>   The expression. </returns>
        ///-------------------------------------------------------------------------------------------------

        public static Expression<Func<T, bool>> GetExpression<T>(IFilter<T> filter) where T : class
        {
            try
            {
                var param = Expression.Parameter(typeof(T), "x");
                Expression expression = Expression.Constant(true);
                var connector = FilterStatementConnector.And;
                foreach (var statement in filter.Statements)
                {
                    Expression expr = null;
                    if (IsList(statement))
                        expr = ProcessListStatement(param, statement);
                    else
                        expr = GetExpression(param, statement);

                    expression = CombineExpressions(expression, expr, connector);
                    connector = statement.Connector;
                }
                return Expression.Lambda<Func<T, bool>>(expression, param);
            }
            catch(Exception ex)
            {
                return Expression.Lambda<Func<T, bool>>(null, null);
            }
            //var param = Expression.Parameter(typeof(T), "type");
            //Expression expression = Expression.Constant(true);
            //var connector = FilterStatementConnector.And;
            //Expression expr = null;
            //foreach (var statement in filter.Statements)
            //{
            //    var propertyExp = Expression.Property(param, statement.PropertyName);

            //    if (IsList(statement))
            //    {
            //        expr = ProcessListStatement(param, statement);
            //    }
            //    else
            //    {
            //        if (propertyExp.Type == typeof(string))
            //        {
            //            MethodInfo method = typeof(string).GetMethod("Contains", new[] { typeof(string) });
            //            var someValue = Expression.Constant(statement.Value, typeof(string));
            //            var containsMethodExp = Expression.Call(propertyExp, method, someValue);

            //            expr = Expression.Lambda<Func<T, bool>>(containsMethodExp, param);
            //        }
            //        else
            //        {
            //            var converter = TypeDescriptor.GetConverter(propertyExp.Type);
            //            var result = converter.ConvertFrom(statement.Value);
            //            var someValue = Expression.Convert(Expression.Constant(result), propertyExp.Type);
            //            var containsMethodExp = Expression.Equal(propertyExp, someValue);
            //            expr = Expression.Lambda<Func<T, bool>>(containsMethodExp, param);
            //        }
            //    }

            //    expression = CombineExpressions(expression, expr, connector);
            //    //connector = statement.Connector;
            //}

            //return Expression.Lambda<Func<T, bool>>(expression, param);
        }

        ///-------------------------------------------------------------------------------------------------
        /// <summary>   Gets an expression. </summary>
        ///
        /// <param name="param">        The parameter. </param>
        /// <param name="statement">    The statement. </param>
        /// <param name="propertyName"> (Optional)
        ///                             Name of the property. </param>
        ///
        /// <returns>   The expression. </returns>
        ///-------------------------------------------------------------------------------------------------

        private static Expression GetExpression(ParameterExpression param, IFilterStatement statement, string propertyName = null)
        {
            Expression member = GetMemberExpression(param, propertyName ?? statement.PropertyName);
            Expression constant = Expression.Constant(statement.Value);
            //**var propertyExp = Expression.Property(param, statement.PropertyName);
            //--------------
            string[] chainProperties = statement.PropertyName.Split('.');

            MemberExpression propertyExp = null;
            for (int i = 0; i < chainProperties.Length; i++)
                if (i == 0)
                    propertyExp = Expression.Property(param, chainProperties[i]);
                else
                    propertyExp = Expression.Property(propertyExp, chainProperties[i]);
            //--------------
            if (propertyExp.Type == typeof(string))
            {
                if (statement.Value is string)
                {
                    var trimMemberCall = Expression.Call(member, trimMethod);
                    member = Expression.Call(trimMemberCall, toLowerMethod);
                    var trimConstantCall = Expression.Call(constant, trimMethod);
                    constant = Expression.Call(trimConstantCall, toLowerMethod);
                }
            }
            else
            {
                var converter = TypeDescriptor.GetConverter(propertyExp.Type);
                var result = converter.ConvertFrom(statement.Value);
                member = Expression.Convert(Expression.Constant(result), propertyExp.Type);
                // var containsMethodExp = Expression.Equal(param, someValue);
                constant = propertyExp;
                statement.Operation = statement.Operation;
            }

            return Expressions[statement.Operation].Invoke(member, constant);
        }

        ///-------------------------------------------------------------------------------------------------
        /// <summary>   Query if 'statement' is list. </summary>
        ///
        /// <param name="statement">    The statement. </param>
        ///
        /// <returns>   True if list, false if not. </returns>
        ///-------------------------------------------------------------------------------------------------

        private static bool IsList(IFilterStatement statement)
        {
            return statement.PropertyName.Contains("[") && statement.PropertyName.Contains("]");
        }

        ///-------------------------------------------------------------------------------------------------
        /// <summary>   Combine expressions. </summary>
        ///
        /// <param name="expr1">        The first expression. </param>
        /// <param name="expr2">        The second expression. </param>
        /// <param name="connector">    The connector. </param>
        ///
        /// <returns>   An Expression. </returns>
        ///-------------------------------------------------------------------------------------------------

        private static Expression CombineExpressions(Expression expr1, Expression expr2, FilterStatementConnector connector)
        {
            return connector == FilterStatementConnector.And ? Expression.AndAlso(expr1, expr2) : Expression.OrElse(expr1, expr2);
        }

        ///-------------------------------------------------------------------------------------------------
        /// <summary>   Process the list statement. </summary>
        ///
        /// <param name="param">        The parameter. </param>
        /// <param name="statement">    The statement. </param>
        ///
        /// <returns>   An Expression. </returns>
        ///-------------------------------------------------------------------------------------------------

        private static Expression ProcessListStatement(ParameterExpression param, IFilterStatement statement)
        {
            var basePropertyName = statement.PropertyName.Substring(0, statement.PropertyName.IndexOf("["));
            var propertyName = statement.PropertyName.Replace(basePropertyName, "").Replace("[", "").Replace("]", "");

            var type = param.Type.GetProperty(basePropertyName).PropertyType.GetGenericArguments()[0];
            ParameterExpression listItemParam = Expression.Parameter(type, "i");
            var lambda = Expression.Lambda(GetExpression(listItemParam, statement, propertyName), listItemParam);
            var member = GetMemberExpression(param, basePropertyName);
            var tipoEnumerable = typeof(Enumerable);
            var anyInfo = tipoEnumerable.GetMethods(BindingFlags.Static | BindingFlags.Public).First(m => m.Name == "Any" && m.GetParameters().Count() == 2);
            anyInfo = anyInfo.MakeGenericMethod(type);
            return Expression.Call(anyInfo, member, lambda);
        }

        ///-------------------------------------------------------------------------------------------------
        /// <summary>   Determines if this collection contains a given object. </summary>
        ///
        /// <param name="member">       The member. </param>
        /// <param name="expression">   The expression. </param>
        ///
        /// <returns>   An Expression. </returns>
        ///-------------------------------------------------------------------------------------------------

        private static Expression Contains(Expression member, Expression expression)
        {
            if (expression is ConstantExpression)
            {
                var constant = (ConstantExpression)expression;
                if (constant.Value is IList && constant.Value.GetType().IsGenericType)
                {
                    var type = constant.Value.GetType();
                    var containsInfo = type.GetMethod("Contains", new[] { type.GetGenericArguments()[0] });
                    var contains = Expression.Call(constant, containsInfo, member);
                    return contains;
                }
            }

            return Expression.Call(member, containsMethod, expression);
            //return Expression.Call(member, containsInfo, expression);
        }

        ///-------------------------------------------------------------------------------------------------
        /// <summary>   Gets member expression. </summary>
        ///
        /// <param name="param">        The parameter. </param>
        /// <param name="propertyName"> Name of the property. </param>
        ///
        /// <returns>   The member expression. </returns>
        ///-------------------------------------------------------------------------------------------------

        private static MemberExpression GetMemberExpression(Expression param, string propertyName)
        {
            if (propertyName.Contains("."))
            {
                int index = propertyName.IndexOf(".");
                var subParam = Expression.Property(param, propertyName.Substring(0, index));
                return GetMemberExpression(subParam, propertyName.Substring(index + 1));
            }

            return Expression.Property(param, propertyName);
        }
    }
}
