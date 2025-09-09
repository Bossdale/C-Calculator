// WARNING
//
// This file has been generated automatically by Visual Studio to store outlets and
// actions made in the UI designer. If it is removed, they will be lost.
// Manual changes to this file may not be handled correctly.
//
using Foundation;
using System.CodeDom.Compiler;

namespace Calculator
{
	[Register ("ViewController")]
	partial class ViewController
	{
		[Outlet]
		AppKit.NSTextField OutputLabel { get; set; }

		[Action ("AdditionButton:")]
		partial void AdditionButton (Foundation.NSObject sender);

		[Action ("ButtonEight:")]
		partial void ButtonEight (Foundation.NSObject sender);

		[Action ("ButtonFive:")]
		partial void ButtonFive (Foundation.NSObject sender);

		[Action ("ButtonFour:")]
		partial void ButtonFour (Foundation.NSObject sender);

		[Action ("ButtonNine:")]
		partial void ButtonNine (Foundation.NSObject sender);

		[Action ("ButtonOne:")]
		partial void ButtonOne (Foundation.NSObject sender);

		[Action ("ButtonSeven:")]
		partial void ButtonSeven (Foundation.NSObject sender);

		[Action ("ButtonSix:")]
		partial void ButtonSix (Foundation.NSObject sender);

		[Action ("ButtonThree:")]
		partial void ButtonThree (Foundation.NSObject sender);

		[Action ("ButtonTwo:")]
		partial void ButtonTwo (Foundation.NSObject sender);

		[Action ("CEButton:")]
		partial void CEButton (Foundation.NSObject sender);

		[Action ("ClearButton:")]
		partial void ClearButton (Foundation.NSObject sender);

		[Action ("DarkModeSwitchButton:")]
		partial void DarkModeSwitchButton (Foundation.NSObject sender);

		[Action ("DifferenceButton:")]
		partial void DifferenceButton (Foundation.NSObject sender);

		[Action ("OutputButton:")]
		partial void OutputButton (Foundation.NSObject sender);

		[Action ("ProductButton:")]
		partial void ProductButton (Foundation.NSObject sender);

		[Action ("QuotientButton:")]
		partial void QuotientButton (Foundation.NSObject sender);

		[Action ("UndoButton:")]
		partial void UndoButton (Foundation.NSObject sender);

		[Action ("ZeroButton:")]
		partial void ZeroButton (Foundation.NSObject sender);
		
		void ReleaseDesignerOutlets ()
		{
			if (OutputLabel != null) {
				OutputLabel.Dispose ();
				OutputLabel = null;
			}
		}
	}
}
