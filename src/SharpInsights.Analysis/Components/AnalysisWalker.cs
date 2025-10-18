using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace SharpInsights.Analysis.Components
{
    public abstract class AnalysisWalker : CSharpSyntaxWalker
    {
        protected AnalysisWalker()
        {
            BeforeHandle = new Dictionary<SyntaxKind, Action<SemanticModel, SyntaxNode>>();
            NextHandle = new Dictionary<SyntaxKind, Action<SemanticModel, SyntaxNode>>();
        }

        protected IDictionary<SyntaxKind, Action<SemanticModel, SyntaxNode>> BeforeHandle { get; }
        protected IDictionary<SyntaxKind, Action<SemanticModel, SyntaxNode>> NextHandle { get; }
        protected SemanticModel? SemanticModel { get; set; }

        public override void VisitAccessorDeclaration(AccessorDeclarationSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitAccessorDeclaration(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitAccessorList(AccessorListSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitAccessorList(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitAliasQualifiedName(AliasQualifiedNameSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitAliasQualifiedName(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitAllowsConstraintClause(AllowsConstraintClauseSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitAllowsConstraintClause(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitAnonymousMethodExpression(AnonymousMethodExpressionSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitAnonymousMethodExpression(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitAnonymousObjectCreationExpression(AnonymousObjectCreationExpressionSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitAnonymousObjectCreationExpression(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitAnonymousObjectMemberDeclarator(AnonymousObjectMemberDeclaratorSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitAnonymousObjectMemberDeclarator(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitArgument(ArgumentSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitArgument(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitArgumentList(ArgumentListSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitArgumentList(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitArrayCreationExpression(ArrayCreationExpressionSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitArrayCreationExpression(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitArrayRankSpecifier(ArrayRankSpecifierSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitArrayRankSpecifier(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitArrayType(ArrayTypeSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitArrayType(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitArrowExpressionClause(ArrowExpressionClauseSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitArrowExpressionClause(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitAssignmentExpression(AssignmentExpressionSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitAssignmentExpression(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitAttribute(AttributeSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitAttribute(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitAttributeArgument(AttributeArgumentSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitAttributeArgument(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitAttributeArgumentList(AttributeArgumentListSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitAttributeArgumentList(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitAttributeList(AttributeListSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitAttributeList(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitAttributeTargetSpecifier(AttributeTargetSpecifierSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitAttributeTargetSpecifier(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitAwaitExpression(AwaitExpressionSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitAwaitExpression(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitBadDirectiveTrivia(BadDirectiveTriviaSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitBadDirectiveTrivia(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitBaseExpression(BaseExpressionSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitBaseExpression(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitBaseList(BaseListSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitBaseList(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitBinaryExpression(BinaryExpressionSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitBinaryExpression(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitBinaryPattern(BinaryPatternSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitBinaryPattern(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitBlock(BlockSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitBlock(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitBracketedArgumentList(BracketedArgumentListSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitBracketedArgumentList(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitBracketedParameterList(BracketedParameterListSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitBracketedParameterList(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitBreakStatement(BreakStatementSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitBreakStatement(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitCasePatternSwitchLabel(CasePatternSwitchLabelSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitCasePatternSwitchLabel(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitCaseSwitchLabel(CaseSwitchLabelSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitCaseSwitchLabel(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitCastExpression(CastExpressionSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitCastExpression(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitCatchClause(CatchClauseSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitCatchClause(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitCatchDeclaration(CatchDeclarationSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitCatchDeclaration(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitCatchFilterClause(CatchFilterClauseSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitCatchFilterClause(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitCheckedExpression(CheckedExpressionSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitCheckedExpression(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitCheckedStatement(CheckedStatementSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitCheckedStatement(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitClassDeclaration(ClassDeclarationSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitClassDeclaration(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitClassOrStructConstraint(ClassOrStructConstraintSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitClassOrStructConstraint(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitCollectionExpression(CollectionExpressionSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitCollectionExpression(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitCompilationUnit(CompilationUnitSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitCompilationUnit(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitConditionalAccessExpression(ConditionalAccessExpressionSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitConditionalAccessExpression(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitConditionalExpression(ConditionalExpressionSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitConditionalExpression(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitConstantPattern(ConstantPatternSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitConstantPattern(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitConstructorConstraint(ConstructorConstraintSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitConstructorConstraint(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitConstructorDeclaration(ConstructorDeclarationSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitConstructorDeclaration(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitConstructorInitializer(ConstructorInitializerSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitConstructorInitializer(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitContinueStatement(ContinueStatementSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitContinueStatement(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitConversionOperatorDeclaration(ConversionOperatorDeclarationSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitConversionOperatorDeclaration(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitConversionOperatorMemberCref(ConversionOperatorMemberCrefSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitConversionOperatorMemberCref(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitCrefBracketedParameterList(CrefBracketedParameterListSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitCrefBracketedParameterList(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitCrefParameter(CrefParameterSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitCrefParameter(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitCrefParameterList(CrefParameterListSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitCrefParameterList(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitDeclarationExpression(DeclarationExpressionSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitDeclarationExpression(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitDeclarationPattern(DeclarationPatternSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitDeclarationPattern(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitDefaultConstraint(DefaultConstraintSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitDefaultConstraint(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitDefaultExpression(DefaultExpressionSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitDefaultExpression(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitDefaultSwitchLabel(DefaultSwitchLabelSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitDefaultSwitchLabel(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitDefineDirectiveTrivia(DefineDirectiveTriviaSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitDefineDirectiveTrivia(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitDelegateDeclaration(DelegateDeclarationSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitDelegateDeclaration(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitDestructorDeclaration(DestructorDeclarationSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitDestructorDeclaration(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitDiscardDesignation(DiscardDesignationSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitDiscardDesignation(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitDiscardPattern(DiscardPatternSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitDiscardPattern(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitDocumentationCommentTrivia(DocumentationCommentTriviaSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitDocumentationCommentTrivia(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitDoStatement(DoStatementSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitDoStatement(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitElementAccessExpression(ElementAccessExpressionSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitElementAccessExpression(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitElementBindingExpression(ElementBindingExpressionSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitElementBindingExpression(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitElifDirectiveTrivia(ElifDirectiveTriviaSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitElifDirectiveTrivia(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitElseClause(ElseClauseSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitElseClause(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitElseDirectiveTrivia(ElseDirectiveTriviaSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitElseDirectiveTrivia(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitEmptyStatement(EmptyStatementSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitEmptyStatement(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitEndIfDirectiveTrivia(EndIfDirectiveTriviaSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitEndIfDirectiveTrivia(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitEndRegionDirectiveTrivia(EndRegionDirectiveTriviaSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitEndRegionDirectiveTrivia(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitEnumDeclaration(EnumDeclarationSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitEnumDeclaration(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitEnumMemberDeclaration(EnumMemberDeclarationSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitEnumMemberDeclaration(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitEqualsValueClause(EqualsValueClauseSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitEqualsValueClause(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitErrorDirectiveTrivia(ErrorDirectiveTriviaSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitErrorDirectiveTrivia(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitEventDeclaration(EventDeclarationSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitEventDeclaration(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitEventFieldDeclaration(EventFieldDeclarationSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitEventFieldDeclaration(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitExplicitInterfaceSpecifier(ExplicitInterfaceSpecifierSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitExplicitInterfaceSpecifier(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitExpressionColon(ExpressionColonSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitExpressionColon(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitExpressionElement(ExpressionElementSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitExpressionElement(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitExpressionStatement(ExpressionStatementSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitExpressionStatement(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitExtensionDeclaration(ExtensionDeclarationSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitExtensionDeclaration(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitExternAliasDirective(ExternAliasDirectiveSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitExternAliasDirective(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitFieldDeclaration(FieldDeclarationSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitFieldDeclaration(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitFieldExpression(FieldExpressionSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitFieldExpression(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitFileScopedNamespaceDeclaration(FileScopedNamespaceDeclarationSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitFileScopedNamespaceDeclaration(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitFinallyClause(FinallyClauseSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitFinallyClause(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitFixedStatement(FixedStatementSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitFixedStatement(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitForEachStatement(ForEachStatementSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitForEachStatement(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitForEachVariableStatement(ForEachVariableStatementSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitForEachVariableStatement(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitForStatement(ForStatementSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitForStatement(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitFromClause(FromClauseSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitFromClause(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitFunctionPointerCallingConvention(FunctionPointerCallingConventionSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitFunctionPointerCallingConvention(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitFunctionPointerParameter(FunctionPointerParameterSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitFunctionPointerParameter(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitFunctionPointerParameterList(FunctionPointerParameterListSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitFunctionPointerParameterList(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitFunctionPointerType(FunctionPointerTypeSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitFunctionPointerType(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitFunctionPointerUnmanagedCallingConvention(FunctionPointerUnmanagedCallingConventionSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitFunctionPointerUnmanagedCallingConvention(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitFunctionPointerUnmanagedCallingConventionList(FunctionPointerUnmanagedCallingConventionListSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitFunctionPointerUnmanagedCallingConventionList(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitGenericName(GenericNameSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitGenericName(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitGlobalStatement(GlobalStatementSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitGlobalStatement(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitGotoStatement(GotoStatementSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitGotoStatement(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitGroupClause(GroupClauseSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitGroupClause(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitIdentifierName(IdentifierNameSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitIdentifierName(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitIfDirectiveTrivia(IfDirectiveTriviaSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitIfDirectiveTrivia(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitIfStatement(IfStatementSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitIfStatement(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitImplicitArrayCreationExpression(ImplicitArrayCreationExpressionSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitImplicitArrayCreationExpression(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitImplicitElementAccess(ImplicitElementAccessSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitImplicitElementAccess(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitImplicitObjectCreationExpression(ImplicitObjectCreationExpressionSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitImplicitObjectCreationExpression(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitImplicitStackAllocArrayCreationExpression(ImplicitStackAllocArrayCreationExpressionSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitImplicitStackAllocArrayCreationExpression(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitIncompleteMember(IncompleteMemberSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitIncompleteMember(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitIndexerDeclaration(IndexerDeclarationSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitIndexerDeclaration(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitIndexerMemberCref(IndexerMemberCrefSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitIndexerMemberCref(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitInitializerExpression(InitializerExpressionSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitInitializerExpression(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitInterfaceDeclaration(InterfaceDeclarationSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitInterfaceDeclaration(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitInterpolatedStringExpression(InterpolatedStringExpressionSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitInterpolatedStringExpression(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitInterpolatedStringText(InterpolatedStringTextSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitInterpolatedStringText(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitInterpolation(InterpolationSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitInterpolation(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitInterpolationAlignmentClause(InterpolationAlignmentClauseSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitInterpolationAlignmentClause(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitInterpolationFormatClause(InterpolationFormatClauseSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitInterpolationFormatClause(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitInvocationExpression(InvocationExpressionSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitInvocationExpression(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitIsPatternExpression(IsPatternExpressionSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitIsPatternExpression(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitJoinClause(JoinClauseSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitJoinClause(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitJoinIntoClause(JoinIntoClauseSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitJoinIntoClause(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitLabeledStatement(LabeledStatementSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitLabeledStatement(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitLeadingTrivia(SyntaxToken token)
        {
            base.VisitLeadingTrivia(token);
        }

        public override void VisitLetClause(LetClauseSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitLetClause(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitLineDirectivePosition(LineDirectivePositionSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitLineDirectivePosition(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitLineDirectiveTrivia(LineDirectiveTriviaSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitLineDirectiveTrivia(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitLineSpanDirectiveTrivia(LineSpanDirectiveTriviaSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitLineSpanDirectiveTrivia(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitListPattern(ListPatternSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitListPattern(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitLiteralExpression(LiteralExpressionSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitLiteralExpression(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitLoadDirectiveTrivia(LoadDirectiveTriviaSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitLoadDirectiveTrivia(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitLocalDeclarationStatement(LocalDeclarationStatementSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitLocalDeclarationStatement(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitLocalFunctionStatement(LocalFunctionStatementSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitLocalFunctionStatement(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitLockStatement(LockStatementSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitLockStatement(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitMakeRefExpression(MakeRefExpressionSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitMakeRefExpression(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitMemberAccessExpression(MemberAccessExpressionSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitMemberAccessExpression(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitMemberBindingExpression(MemberBindingExpressionSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitMemberBindingExpression(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitMethodDeclaration(MethodDeclarationSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitMethodDeclaration(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitNameColon(NameColonSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitNameColon(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitNameEquals(NameEqualsSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitNameEquals(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitNameMemberCref(NameMemberCrefSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitNameMemberCref(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitNamespaceDeclaration(NamespaceDeclarationSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitNamespaceDeclaration(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitNullableDirectiveTrivia(NullableDirectiveTriviaSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitNullableDirectiveTrivia(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitNullableType(NullableTypeSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitNullableType(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitObjectCreationExpression(ObjectCreationExpressionSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitObjectCreationExpression(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitOmittedArraySizeExpression(OmittedArraySizeExpressionSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitOmittedArraySizeExpression(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitOmittedTypeArgument(OmittedTypeArgumentSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitOmittedTypeArgument(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitOperatorDeclaration(OperatorDeclarationSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitOperatorDeclaration(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitOperatorMemberCref(OperatorMemberCrefSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitOperatorMemberCref(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitOrderByClause(OrderByClauseSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitOrderByClause(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitOrdering(OrderingSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitOrdering(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitParameter(ParameterSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitParameter(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitParameterList(ParameterListSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitParameterList(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitParenthesizedExpression(ParenthesizedExpressionSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitParenthesizedExpression(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitParenthesizedLambdaExpression(ParenthesizedLambdaExpressionSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitParenthesizedLambdaExpression(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitParenthesizedPattern(ParenthesizedPatternSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitParenthesizedPattern(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitParenthesizedVariableDesignation(ParenthesizedVariableDesignationSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitParenthesizedVariableDesignation(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitPointerType(PointerTypeSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitPointerType(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitPositionalPatternClause(PositionalPatternClauseSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitPositionalPatternClause(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitPostfixUnaryExpression(PostfixUnaryExpressionSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitPostfixUnaryExpression(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitPragmaChecksumDirectiveTrivia(PragmaChecksumDirectiveTriviaSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitPragmaChecksumDirectiveTrivia(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitPragmaWarningDirectiveTrivia(PragmaWarningDirectiveTriviaSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitPragmaWarningDirectiveTrivia(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitPredefinedType(PredefinedTypeSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitPredefinedType(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitPrefixUnaryExpression(PrefixUnaryExpressionSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitPrefixUnaryExpression(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitPrimaryConstructorBaseType(PrimaryConstructorBaseTypeSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitPrimaryConstructorBaseType(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitPropertyDeclaration(PropertyDeclarationSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitPropertyDeclaration(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitPropertyPatternClause(PropertyPatternClauseSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitPropertyPatternClause(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitQualifiedCref(QualifiedCrefSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitQualifiedCref(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitQualifiedName(QualifiedNameSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitQualifiedName(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitQueryBody(QueryBodySyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitQueryBody(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitQueryContinuation(QueryContinuationSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitQueryContinuation(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitQueryExpression(QueryExpressionSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitQueryExpression(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitRangeExpression(RangeExpressionSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitRangeExpression(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitRecordDeclaration(RecordDeclarationSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitRecordDeclaration(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitRecursivePattern(RecursivePatternSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitRecursivePattern(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitReferenceDirectiveTrivia(ReferenceDirectiveTriviaSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitReferenceDirectiveTrivia(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitRefExpression(RefExpressionSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitRefExpression(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitRefStructConstraint(RefStructConstraintSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitRefStructConstraint(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitRefType(RefTypeSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitRefType(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitRefTypeExpression(RefTypeExpressionSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitRefTypeExpression(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitRefValueExpression(RefValueExpressionSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitRefValueExpression(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitRegionDirectiveTrivia(RegionDirectiveTriviaSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitRegionDirectiveTrivia(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitRelationalPattern(RelationalPatternSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitRelationalPattern(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitReturnStatement(ReturnStatementSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitReturnStatement(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitScopedType(ScopedTypeSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitScopedType(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitSelectClause(SelectClauseSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitSelectClause(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitShebangDirectiveTrivia(ShebangDirectiveTriviaSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitShebangDirectiveTrivia(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitSimpleBaseType(SimpleBaseTypeSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitSimpleBaseType(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitSimpleLambdaExpression(SimpleLambdaExpressionSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitSimpleLambdaExpression(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitSingleVariableDesignation(SingleVariableDesignationSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitSingleVariableDesignation(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitSizeOfExpression(SizeOfExpressionSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitSizeOfExpression(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitSkippedTokensTrivia(SkippedTokensTriviaSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitSkippedTokensTrivia(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitSlicePattern(SlicePatternSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitSlicePattern(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitSpreadElement(SpreadElementSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitSpreadElement(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitStackAllocArrayCreationExpression(StackAllocArrayCreationExpressionSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitStackAllocArrayCreationExpression(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitStructDeclaration(StructDeclarationSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitStructDeclaration(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitSubpattern(SubpatternSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitSubpattern(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitSwitchExpression(SwitchExpressionSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitSwitchExpression(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitSwitchExpressionArm(SwitchExpressionArmSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitSwitchExpressionArm(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitSwitchSection(SwitchSectionSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitSwitchSection(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitSwitchStatement(SwitchStatementSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitSwitchStatement(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitThisExpression(ThisExpressionSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitThisExpression(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitThrowExpression(ThrowExpressionSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitThrowExpression(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitThrowStatement(ThrowStatementSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitThrowStatement(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitToken(SyntaxToken token)
        {
            base.VisitToken(token);
        }

        public override void VisitTrailingTrivia(SyntaxToken token)
        {
            base.VisitTrailingTrivia(token);
        }

        public override void VisitTrivia(SyntaxTrivia trivia)
        {
            base.VisitTrivia(trivia);
        }

        public override void VisitTryStatement(TryStatementSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitTryStatement(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitTupleElement(TupleElementSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitTupleElement(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitTupleExpression(TupleExpressionSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitTupleExpression(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitTupleType(TupleTypeSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitTupleType(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitTypeArgumentList(TypeArgumentListSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitTypeArgumentList(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitTypeConstraint(TypeConstraintSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitTypeConstraint(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitTypeCref(TypeCrefSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitTypeCref(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitTypeOfExpression(TypeOfExpressionSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitTypeOfExpression(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitTypeParameter(TypeParameterSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitTypeParameter(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitTypeParameterConstraintClause(TypeParameterConstraintClauseSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitTypeParameterConstraintClause(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitTypeParameterList(TypeParameterListSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitTypeParameterList(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitTypePattern(TypePatternSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitTypePattern(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitUnaryPattern(UnaryPatternSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitUnaryPattern(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitUndefDirectiveTrivia(UndefDirectiveTriviaSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitUndefDirectiveTrivia(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitUnsafeStatement(UnsafeStatementSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitUnsafeStatement(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitUsingDirective(UsingDirectiveSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitUsingDirective(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitUsingStatement(UsingStatementSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitUsingStatement(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitVariableDeclaration(VariableDeclarationSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitVariableDeclaration(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitVariableDeclarator(VariableDeclaratorSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitVariableDeclarator(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitVarPattern(VarPatternSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitVarPattern(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitWarningDirectiveTrivia(WarningDirectiveTriviaSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitWarningDirectiveTrivia(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitWhenClause(WhenClauseSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitWhenClause(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitWhereClause(WhereClauseSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitWhereClause(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitWhileStatement(WhileStatementSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitWhileStatement(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitWithExpression(WithExpressionSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitWithExpression(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitXmlCDataSection(XmlCDataSectionSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitXmlCDataSection(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitXmlComment(XmlCommentSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitXmlComment(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitXmlCrefAttribute(XmlCrefAttributeSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitXmlCrefAttribute(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitXmlElement(XmlElementSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitXmlElement(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitXmlElementEndTag(XmlElementEndTagSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitXmlElementEndTag(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitXmlElementStartTag(XmlElementStartTagSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitXmlElementStartTag(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitXmlEmptyElement(XmlEmptyElementSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitXmlEmptyElement(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitXmlName(XmlNameSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitXmlName(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitXmlNameAttribute(XmlNameAttributeSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitXmlNameAttribute(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitXmlPrefix(XmlPrefixSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitXmlPrefix(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitXmlProcessingInstruction(XmlProcessingInstructionSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitXmlProcessingInstruction(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitXmlText(XmlTextSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitXmlText(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitXmlTextAttribute(XmlTextAttributeSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitXmlTextAttribute(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

        public override void VisitYieldStatement(YieldStatementSyntax node)
        {
            if (BeforeHandle.TryGetValue(node.Kind(), out var action) && SemanticModel is not null)
                action(SemanticModel, node);

            base.VisitYieldStatement(node);

            if (NextHandle.TryGetValue(node.Kind(), out var actionNext) && SemanticModel is not null)
                actionNext(SemanticModel, node);
        }

    }
}