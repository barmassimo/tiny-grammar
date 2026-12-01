using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

using MB.TinyGrammar.Core;
using MB.TinyGrammar.Core.Parsers;
using System.IO;

namespace MB.TinyGrammar.Core.Test
{
    public class Tests
    {
        [Fact]
        public void AddSymbol()
        {
            var g = new Grammar();
            Assert.Empty(g.Symbols);

            var subject = new Symbol("SUBJECT");
            g.AddSymbol(subject);

            Assert.Single(g.Symbols);
        }

        [Fact]
        public void AddExistingSymbolFails()
        {
            var g = new Grammar();

            var subject = new Symbol("SUBJECT");
            g.AddSymbol(subject);

            Exception ex = Assert.Throws<TinyGrammarException>(() => g.AddSymbol(subject));
            Assert.Equal("Symbol already present.", ex.Message);

            Assert.Single(g.Symbols);
        }

        [Fact]
        public void AddSubstitution()
        {
            var g = new Grammar();

            var subject = new Symbol("SUBJECT");
            g.AddSubstitution(subject, new Sentence("John"));

            Assert.Single(g.Symbols);
            Assert.Single(g.Substitutions);
            Assert.Equal(subject, g.Substitutions[0].Symbol);
        }

        /*
        [Fact]
        public void AddExistingSubstitutionFails()
        {
            var g = new Grammar();

            var subject = new Symbol("SUBJECT");
            var sentence = new Sentence("John");

            g.AddSubstitution(new Substitution(subject, sentence));

            Exception ex = Assert.Throws<TinyGrammarException>(() => g.AddSubstitution(subject, sentence));
            Assert.Equal("Substitution already present.", ex.Message);

            Assert.Equal(1, g.Symbols.Count);
            Assert.Equal(1, g.Substitutions.Count);
            Assert.Equal(subject, g.Substitutions[0].Symbol);
        }
        */

        [Fact]
        public void SimpleGeneration()
        {
            var g = new Grammar();

            var subject = new Symbol("SUBJECT");

            var substitution = new Substitution(subject, new Sentence("John"));
            g.AddSubstitution(substitution);

            var startSentence = new Sentence("{SUBJECT} is a subject.");

            var result = g.ApplySubstitution(startSentence, substitution);

            Assert.Equal("John is a subject.", result.FinalOutput);
        }

        [Fact]
        public void SimpleGenerationWithBrace()
        {
            var g = new Grammar();

            var subject = new Symbol("SUBJECT");

            var substitution = new Substitution(subject, new Sentence("John"));
            g.AddSubstitution(substitution);

            var startSentence = new Sentence("{SUBJECT} is a subject {{brace test: {{SUBJECT}}, {{HELLO!}}}}.");

            var result = g.ApplySubstitution(startSentence, substitution);

            Assert.Equal("John is a subject {brace test: {SUBJECT}, {HELLO!}}.", result.FinalOutput);
        }

        [Fact]
        public void SimpleGenerationWithBrace2()
        {
            var g = new Grammar();

            var subject = new Symbol("SUBJECT");

            var substitution = new Substitution(subject, new Sentence("John"));
            g.AddSubstitution(substitution);

            var startSentence = new Sentence("{{SUBJECT}} is a symbol, {{ is a brace.");

            var result = g.ApplySubstitution(startSentence, substitution);

            Assert.Equal("{SUBJECT} is a symbol, { is a brace.", result.FinalOutput);
        }

        [Fact]
        public void SimpleGenerationWithVerticalBar()
        {
            var g = new Grammar();

            var substitution = new Substitution(new Symbol("VERTICAL_BAR"), new Sentence("this is a vertical bar: ||."));
            g.AddSubstitution(substitution);

            var startSentence = new Sentence("A vertical bar test: {VERTICAL_BAR}");

            var result = g.ApplySubstitution(startSentence, substitution);

            Assert.Equal("A vertical bar test: this is a vertical bar: |.", result.FinalOutput);
        }

        [Fact]
        public void GenerationWithMultipleOption()
        {
            var g = new Grammar();

            var subject = new Symbol("SUBJECT");
            var animal = new Symbol("ANIMAL");
            var person = new Symbol("PERSON");

            g.AddSubstitution(new Substitution(subject, new Sentence("{ANIMAL}")));
            g.AddSubstitution(new Substitution(subject, new Sentence("{PERSON}")));
            g.AddSubstitution(new Substitution(animal, new Sentence("a dog")));
            g.AddSubstitution(new Substitution(animal, new Sentence("a cat")));
            g.AddSubstitution(new Substitution(person, new Sentence("John")));

            var startSentence = new Sentence("This is {SUBJECT}.");

            var results = new string[100];
            for (int i = 0; i < 100; i++)
            {
                var result = g.ApplyRandomSubstitution(startSentence, subject);
                result = g.ApplyRandomSubstitution(result, animal);
                result = g.ApplyRandomSubstitution(result, person);

                results[i] = result.FinalOutput;
            }

            Assert.True(results.Contains("This is a dog."));
            Assert.True(results.Contains("This is a cat."));
            Assert.True(results.Contains("This is John."));
        }

        [Fact]
        public void GenerationWithAllSubstitutions()
        {
            var g = new Grammar();

            var subject = new Symbol("SUBJECT");
            var animal = new Symbol("ANIMAL");
            var person = new Symbol("PERSON");

            g.AddSubstitution(new Substitution(subject, new Sentence("{ANIMAL}")));
            g.AddSubstitution(new Substitution(subject, new Sentence("{PERSON}")));
            g.AddSubstitution(new Substitution(animal, new Sentence("a dog")));
            g.AddSubstitution(new Substitution(animal, new Sentence("a cat")));
            g.AddSubstitution(new Substitution(person, new Sentence("John")));

            var startSentence = new Sentence("This is {SUBJECT}.");

            var results = new string[100];
            for (int i = 0; i < 100; i++)
            {
                var result = g.ApplyAllSubstitutions(startSentence);
                results[i] = result.FinalOutput;
            }

            Assert.True(results.Contains("This is a dog."));
            Assert.True(results.Contains("This is a cat."));
            Assert.True(results.Contains("This is John."));
        }

        [Fact]
        public void GenerationStopsAtTheDefaultIterationLimit()
        {
            var grammar = new Grammar();
            grammar.AddSubstitution("A", "x {A}");

            var error = Assert.Throws<TinyGrammarException>(() => grammar.ApplyAllSubstitutions());

            Assert.Equal("Generation did not converge within 1000 passes.", error.Message);
        }

        [Fact]
        public void GenerationCanApplySeveralSubstitutionsInOneIteration()
        {
            var grammar = new Grammar();
            grammar.AddSubstitution("A", "x");
            grammar.AddSubstitution("B", "y");
            grammar.AddSubstitution("C", "z");
            var start = new Sentence("{A} {B} {C}");

            var result = grammar.ApplyAllSubstitutions(start, maxIterations: 2);

            Assert.Equal("x y z", result.FinalOutput);
        }

        [Fact]
        public void GenerationUsesTheSpecifiedIterationLimit()
        {
            var grammar = new Grammar();
            grammar.AddSubstitution("A", "{B}");
            grammar.AddSubstitution("B", "x");

            var error = Assert.Throws<TinyGrammarException>(() => grammar.ApplyAllSubstitutions(maxIterations: 2));

            Assert.Equal("Generation did not converge within 2 passes.", error.Message);
            Assert.Equal("x", grammar.ApplyAllSubstitutions(maxIterations: 3).FinalOutput);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void GenerationRequiresAPositiveIterationLimit(int maxIterations)
        {
            var grammar = new Grammar();
            grammar.AddSubstitution("A", "x");

            Assert.Throws<ArgumentOutOfRangeException>("maxIterations", () => grammar.ApplyAllSubstitutions(maxIterations));
        }

        [Fact]
        public void ParseFromFile()
        {
            var parser = new TextParser();

            var text = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Examples", "grammarExample.txt"));

            var g = parser.GrammarFromText(text);

            Assert.Equal("SUBJECT", g.StartSymbol.Name);

            Assert.Equal(3, g.Symbols.Count);
            Assert.Equal("SUBJECT", g.Symbols[0].Name);
            Assert.Equal("ANIMAL", g.Symbols[1].Name);
            Assert.Equal("PERSON", g.Symbols[2].Name);

            Assert.Equal(6, g.Substitutions.Count);
            Assert.Equal(g.Substitutions[0].Symbol, g.Symbols[0]);
            Assert.Equal(g.Substitutions[1].Symbol, g.Symbols[0]);
            Assert.Equal(g.Substitutions[2].Symbol, g.Symbols[1]);
            Assert.Equal(g.Substitutions[3].Symbol, g.Symbols[1]);
            Assert.Equal(g.Substitutions[4].Symbol, g.Symbols[1]);
            Assert.Equal(g.Substitutions[5].Symbol, g.Symbols[2]);
            Assert.Equal("{ANIMAL}", g.Substitutions[0].Sentence.Expression);
            Assert.Equal("{PERSON}", g.Substitutions[1].Sentence.Expression);
            Assert.Equal("a dog", g.Substitutions[2].Sentence.Expression);
            Assert.Equal("a cat", g.Substitutions[3].Sentence.Expression);
            Assert.Equal("{PERSON}'s dog", g.Substitutions[4].Sentence.Expression);
            Assert.Equal("John", g.Substitutions[5].Sentence.Expression);

            var results = new string[100];
            for (int i = 0; i < 100; i++)
            {
                var result = g.ApplyAllSubstitutions();
                results[i] = result.FinalOutput;
            }

            Assert.True(results.Contains("a dog"));
            Assert.True(results.Contains("a cat"));
            Assert.True(results.Contains("John"));
            Assert.True(results.Contains("John's dog"));
        }


        [Fact]
        public void ParseFromFileItalianGrammar()
        {
            var parser = new TextParser();

            var text = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Examples", "tecnicheseGrammarExample.txt"));

            var g = parser.GrammarFromText(text);

            Sentence result;

            var results = new string[200];
            for (int i = 0; i < 100; i++)
            {
                result = g.ApplyAllSubstitutions(new Sentence("{titolo}"));
                results[i] = result.FinalOutput;

                result = g.ApplyAllSubstitutions(new Sentence("{periodo}."));
                results[i+100] = result.FinalOutput;
            }
        }
    }
}
