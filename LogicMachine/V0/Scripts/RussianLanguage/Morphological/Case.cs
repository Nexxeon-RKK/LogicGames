using System;
using System.Collections.Generic;
using System.Text;

namespace LogicMachine.V0.Scripts.RussianLanguage
{
    internal enum Case
    {
        /// <summary>
        /// Именительный.  Вопросы: Кто? Что?  Предлоги: отсутсвуют
        /// </summary>
        Nominative,

        /// <summary>
        /// Родительный.  Вопросы: Кого? Чего?  Предлоги: отсутсвуют
        /// </summary>
        Genitive,

        /// <summary>
        /// Дательный.  Вопросы: Кому? Чему?  Предлоги: отсутсвуют
        /// </summary>
        Dative,

        /// <summary>
        /// Винительный.  Вопросы: Кого? Что?  Предлоги: отсутсвуют
        /// </summary>
        Accusative,

        /// <summary>
        /// Творительный.  Вопросы: Кем? Чем?  Предлоги: отсутсвуют
        /// </summary>
        Ablative,

        /// <summary>
        /// Предложный.  Вопросы: О ком? О чём?  Предлоги: отсутсвуют
        /// </summary>
        Prepositional
    }
}
