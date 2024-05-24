
namespace TSmart.Controllers
{
    public class SwipeThresholdBehavior : Behavior<SwipeView>
    {
        private const double SwipeThreshold = 100; // Define your threshold distance
        private double _totalX;
        private bool _swipeRecognized;

        protected override void OnAttachedTo(SwipeView bindable)
        {
            base.OnAttachedTo(bindable);
            var panGesture = new PanGestureRecognizer();
            panGesture.PanUpdated += OnPanUpdated;
            bindable.GestureRecognizers.Add(panGesture);
        }

        protected override void OnDetachingFrom(SwipeView bindable)
        {
            base.OnDetachingFrom(bindable);
            if (bindable.GestureRecognizers[0] is PanGestureRecognizer panGesture)
            {
                panGesture.PanUpdated -= OnPanUpdated;
            }
        }

        private void OnPanUpdated(object sender, PanUpdatedEventArgs e)
        {
            if (sender is SwipeView swipeView)
            {
                switch (e.StatusType)
                {
                    case GestureStatus.Started:
                        _totalX = 0;
                        _swipeRecognized = false;
                        break;
                    case GestureStatus.Running:
                        _totalX += e.TotalX;
                        if (Math.Abs(_totalX) > SwipeThreshold && !_swipeRecognized)
                        {
                            _swipeRecognized = true;
                            // Trigger the action (e.g., show SwipeItems)
                            swipeView.Open(OpenSwipeItem.RightItems);
                        }
                        break;
                    case GestureStatus.Completed:
                        // Reset the swipe distance and recognition flag
                        _totalX = 0;
                        _swipeRecognized = false;
                        break;
                }
            }
        }
    }
}
