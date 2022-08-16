<template>
  <div class="main">
    <!--<div class="card-primary">
      <div class="header">
        <p>{{ currentCard + 1 }}</p>
        <div class="question" v-show="!isFlipped">
          <p>{{ $store.state.DeckOfCards[currentCard].question }}</p>
          <button
            type="button"
            class="btn"
            id="flip"
            v-on:click="isFlipped = !isFlipped"
          >
            Flip
          </button>
        </div>
        <div class="answer" v-show="isFlipped">
          <p>{{ $store.state.DeckOfCards[currentCard].answer }}</p>
          <div class="buttons">
            <button id="correct" v-on:click="markCorrect()">Correct</button>
            <button id="wrong" v-on:click="markIncorrect()">Incorrect</button>
          </div>
        </div>
      </div>
    </div>
    <div>
      <button v-on:click="completeSession()">Complete Session</button>
    </div>-->
    <div class="flash-card-div" v-bind:style="backGround">
      <div id="top-of-card">
        <p class="question">Question:</p>
      </div>
    </div>
  </div>
</template>

<script>
export default {
  data() {
    return {
      currentCard: 0,
      isFlipped: false,
    };
  },
  methods: {
    nextCard() {
      if (this.currentCard < this.$store.state.DeckOfCards.length - 1) {
        this.currentCard++;
        this.isFlipped = false;
      } else {
        this.$router.push({ name: "result" });
      }
    },

    previousCard() {
      if (this.currentCard > 0) {
        this.currentCard--;
      }
    },

    completeSession() {
      this.$router.push({ name: "result" });
    },

    markCorrect() {
      this.$store.commit("QUESTION_ANSWERED", true);
      this.nextCard();
    },

    markIncorrect() {
      this.$store.commit("QUESTION_ANSWERED", false);
      this.nextCard();
    },
  },
  computed: {
    backGround() {
      return {
        backgroundImage: `url(${require("../../public/index-card-resized.jpg")})`,
      };
    },
  },
};
</script>

<style scoped>
.question {
  font-size: 60px;
}

.flash-card-div {
  width: 800px;
  height: 480px;
  margin-top: 40px;
}

.main {
  display: flex;
  justify-content: center;
}

.card {
  display: grid;
  grid-template-areas:
    "top top top"
    "question question question"
    "correct middle wrong";
}
.header {
  display: grid;
  grid-area: top;
  font-weight: bold;
  text-align: center;
}
#correct {
  background-color: green;
  grid-area: correct;
}
#wrong {
  grid-area: wrong;
  background-color: red;
}
</style>