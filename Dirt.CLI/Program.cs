using Dirt.Interpreter;
using Dirt.Lexer;
using Dirt.Parser;
using Dirt.Parser.Nodes;
using Dirt.TypeChecker;
using System.Linq.Expressions;

string path = args.Length > 0 ? args[0] : "test.dirt";
string source = File.ReadAllText(path);

Lexer lexer = new Lexer(source);
List<Token> tokens = lexer.Tokenize();

Parser parser = new Parser(tokens);
List<AstNode> ast = parser.Parse();

TypeChecker checker = new TypeChecker();
checker.Check(ast);

Interpreter interpreter = new Interpreter();
interpreter.Run(ast);