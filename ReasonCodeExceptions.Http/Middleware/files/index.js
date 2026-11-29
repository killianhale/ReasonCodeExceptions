
function loadPageUI() {
    var appProblems = window['app-problems'];
    var exceptions = appProblems.ReasonCodeExceptions;
    
    for (var i = 0; i < exceptions.length; i++) {
        var {Id, Name, ProblemDetails, References } = exceptions[i];

        var buttonCollapsed = location.hash === `#${Id}` ? '' : 'collapsed';
        var contentShown = location.hash === `#${Id}` ? 'show' : '';
        
        var problemDiv = document.createElement('div');
        problemDiv.innerHTML = `
<div class="accordion" id="accordion${Id}">
  <div class="accordion-item status${ProblemDetails.status}">
    <h2 class="accordion-header">
      <a id="${Id}" href="#${Id}">
        <button class="accordion-button ${buttonCollapsed}" type="button" data-bs-toggle="collapse" data-bs-target="#collapse${Id}" aria-expanded="true" aria-controls="collapse${Id}">
          <span class="badge">${ProblemDetails.status}</span> ${Name}
        </button>
      </a>
    </h2>
    <div id="collapse${Id}" class="accordion-collapse collapse ${contentShown}" data-bs-parent="#accordion${Id}">
      <div class="accordion-body">
        <strong>This is the first item's accordion body.</strong> It is shown by default, until the collapse plugin adds the appropriate classes that we use to style each element. These classes control the overall appearance, as well as the showing and hiding via CSS transitions. You can modify any of this with custom CSS or overriding our default variables. It's also worth noting that just about any HTML can go within the <code>.accordion-body</code>, though the transition does limit overflow.
      </div>
    </div>
  </div>
</div>
`;
        
        document.getElementById('content').appendChild(problemDiv);
    }
}